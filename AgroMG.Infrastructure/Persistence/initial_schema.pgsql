BEGIN;

CREATE EXTENSION IF NOT EXISTS pgcrypto;

CREATE TABLE IF NOT EXISTS public.usuarios_perfiles (
    usuario_id uuid PRIMARY KEY REFERENCES auth.users(id) ON DELETE CASCADE,
    nombre_completo varchar(200) NOT NULL,
    rol varchar(20) NOT NULL DEFAULT 'Consulta' CHECK (rol IN ('Administrador', 'Capturista', 'Consulta')),
    activo boolean NOT NULL DEFAULT true,
    creado_en timestamptz NOT NULL DEFAULT now()
);

CREATE OR REPLACE FUNCTION public.agromg_role()
RETURNS text
LANGUAGE sql
STABLE
SECURITY DEFINER
SET search_path = ''
AS $$
    SELECT coalesce(
        (SELECT CASE
            WHEN lower(perfil.rol) = lower(auth.jwt() -> 'app_metadata' ->> 'agromg_role') THEN lower(perfil.rol)
            ELSE 'sin_acceso'
		  END
		 FROM public.usuarios_perfiles AS perfil
         WHERE perfil.usuario_id = auth.uid() AND perfil.activo),
        'sin_acceso');
$$;

CREATE TABLE IF NOT EXISTS public.clientes (
	id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
	nombre varchar(250) NOT NULL,
	rfc varchar(13),
	domicilio varchar(500) NOT NULL DEFAULT '',
	telefono varchar(30) NOT NULL DEFAULT '',
	fecha_registro timestamptz NOT NULL DEFAULT now(),
	activo boolean NOT NULL DEFAULT true,
	CONSTRAINT clientes_rfc_formato CHECK (rfc IS NULL OR rfc ~ '^[A-Za-z&Ññ]{3,4}[0-9]{6}[A-Za-z0-9]{3}$')
);

CREATE TABLE IF NOT EXISTS public.productos (
	id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
	nombre varchar(200) NOT NULL,
	presentacion varchar(100) NOT NULL,
	unidad_medida varchar(30) NOT NULL,
	precio_sugerido numeric(18,4) NOT NULL DEFAULT 0 CHECK (precio_sugerido >= 0),
	activo boolean NOT NULL DEFAULT true,
	creado_en timestamptz NOT NULL DEFAULT now()
);

CREATE TABLE IF NOT EXISTS public.notas (
	id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
	folio varchar(80) NOT NULL UNIQUE,
	fecha date NOT NULL,
	cliente_id uuid NOT NULL REFERENCES public.clientes(id) ON DELETE RESTRICT,
	subtotal numeric(18,2) NOT NULL CHECK (subtotal >= 0),
	iva numeric(18,2) NOT NULL DEFAULT 0 CHECK (iva >= 0),
	total_declarado numeric(18,2) NOT NULL CHECK (total_declarado >= 0),
	total_calculado numeric(18,2) NOT NULL CHECK (total_calculado >= 0),
	estado_validacion varchar(30) NOT NULL DEFAULT 'PendingReview'
		CHECK (estado_validacion IN ('PendingReview', 'Validated', 'Discrepancy')),
	usuario_responsable_id uuid NOT NULL REFERENCES public.usuarios_perfiles(usuario_id) ON DELETE RESTRICT,
	creado_en timestamptz NOT NULL DEFAULT now()
);

CREATE TABLE IF NOT EXISTS public.detalle_notas (
	id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
	nota_id uuid NOT NULL REFERENCES public.notas(id) ON DELETE CASCADE,
	producto_id uuid REFERENCES public.productos(id) ON DELETE SET NULL,
	descripcion_original varchar(500) NOT NULL,
	cantidad numeric(18,4) NOT NULL CHECK (cantidad > 0),
	unidad_medida varchar(30) NOT NULL,
	precio_unitario numeric(18,4) NOT NULL CHECK (precio_unitario >= 0),
	importe numeric(18,2) NOT NULL CHECK (importe >= 0)
);

CREATE TABLE IF NOT EXISTS public.imagenes_notas (
	id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
	nota_id uuid NOT NULL REFERENCES public.notas(id) ON DELETE CASCADE,
	ruta_almacenamiento varchar(1000) NOT NULL,
	tipo_contenido varchar(100) NOT NULL,
	tamano_bytes bigint NOT NULL CHECK (tamano_bytes > 0),
	subida_en timestamptz NOT NULL DEFAULT now()
);

CREATE TABLE IF NOT EXISTS public.abonos (
	id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
	cliente_id uuid NOT NULL REFERENCES public.clientes(id) ON DELETE RESTRICT,
	fecha timestamptz NOT NULL DEFAULT now(),
	monto numeric(18,2) NOT NULL CHECK (monto > 0),
	referencia varchar(150),
	metodo_pago varchar(40) NOT NULL,
	usuario_responsable_id uuid NOT NULL REFERENCES public.usuarios_perfiles(usuario_id) ON DELETE RESTRICT,
	creado_en timestamptz NOT NULL DEFAULT now()
);

CREATE TABLE IF NOT EXISTS public.aplicaciones_abonos (
	id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
	abono_id uuid NOT NULL REFERENCES public.abonos(id) ON DELETE RESTRICT,
	nota_id uuid NOT NULL REFERENCES public.notas(id) ON DELETE RESTRICT,
	monto_aplicado numeric(18,2) NOT NULL CHECK (monto_aplicado > 0),
	aplicado_en timestamptz NOT NULL DEFAULT now(),
	CONSTRAINT aplicaciones_abonos_unicas UNIQUE (abono_id, nota_id)
);

CREATE TABLE IF NOT EXISTS public.facturas_preparadas (
	id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
	cliente_id uuid NOT NULL REFERENCES public.clientes(id) ON DELETE RESTRICT,
	nombre varchar(200) NOT NULL,
	total numeric(18,2) NOT NULL CHECK (total >= 0),
	usuario_responsable_id uuid NOT NULL REFERENCES public.usuarios_perfiles(usuario_id) ON DELETE RESTRICT,
	creado_en timestamptz NOT NULL DEFAULT now()
);

CREATE TABLE IF NOT EXISTS public.factura_notas (
	factura_preparada_id uuid NOT NULL REFERENCES public.facturas_preparadas(id) ON DELETE CASCADE,
	nota_id uuid NOT NULL REFERENCES public.notas(id) ON DELETE RESTRICT,
	PRIMARY KEY (factura_preparada_id, nota_id)
);

CREATE TABLE IF NOT EXISTS public.auditoria (
	id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
	usuario_id uuid REFERENCES public.usuarios_perfiles(usuario_id) ON DELETE SET NULL,
	accion varchar(100) NOT NULL,
	entidad varchar(100) NOT NULL,
	entidad_id uuid,
	metadatos jsonb,
	creado_en timestamptz NOT NULL DEFAULT now()
);

CREATE INDEX IF NOT EXISTS ix_notas_cliente_fecha ON public.notas (cliente_id, fecha DESC);
CREATE INDEX IF NOT EXISTS ix_notas_responsable ON public.notas (usuario_responsable_id);
CREATE INDEX IF NOT EXISTS ix_detalle_notas_nota ON public.detalle_notas (nota_id);
CREATE INDEX IF NOT EXISTS ix_detalle_notas_producto ON public.detalle_notas (producto_id);
CREATE INDEX IF NOT EXISTS ix_imagenes_notas_nota ON public.imagenes_notas (nota_id);
CREATE INDEX IF NOT EXISTS ix_abonos_cliente_fecha ON public.abonos (cliente_id, fecha DESC);
CREATE INDEX IF NOT EXISTS ix_aplicaciones_nota ON public.aplicaciones_abonos (nota_id);
CREATE INDEX IF NOT EXISTS ix_facturas_cliente_fecha ON public.facturas_preparadas (cliente_id, creado_en DESC);
CREATE INDEX IF NOT EXISTS ix_auditoria_fecha ON public.auditoria (creado_en DESC);

INSERT INTO storage.buckets (id, name, public)
VALUES ('remisiones-originales', 'remisiones-originales', false)
ON CONFLICT (id) DO NOTHING;

DROP POLICY IF EXISTS remisiones_lectura ON storage.objects;
CREATE POLICY remisiones_lectura ON storage.objects FOR SELECT TO authenticated
USING (bucket_id = 'remisiones-originales');
DROP POLICY IF EXISTS remisiones_captura ON storage.objects;
CREATE POLICY remisiones_captura ON storage.objects FOR INSERT TO authenticated
WITH CHECK (bucket_id = 'remisiones-originales' AND public.agromg_role() IN ('administrador', 'capturista'));
DROP POLICY IF EXISTS remisiones_actualizacion ON storage.objects;
CREATE POLICY remisiones_actualizacion ON storage.objects FOR UPDATE TO authenticated
USING (bucket_id = 'remisiones-originales' AND public.agromg_role() IN ('administrador', 'capturista'))
WITH CHECK (bucket_id = 'remisiones-originales' AND public.agromg_role() IN ('administrador', 'capturista'));
DROP POLICY IF EXISTS remisiones_eliminacion ON storage.objects;
CREATE POLICY remisiones_eliminacion ON storage.objects FOR DELETE TO authenticated
USING (bucket_id = 'remisiones-originales' AND public.agromg_role() = 'administrador');

CREATE OR REPLACE FUNCTION public.validar_aplicacion_abono()
RETURNS trigger
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public, pg_temp
AS $$
DECLARE
	abono public.abonos%ROWTYPE;
	nota public.notas%ROWTYPE;
	total_abonado numeric(18,2);
	total_aplicado_abono numeric(18,2);
	total_aplicado_nota numeric(18,2);
BEGIN
	SELECT * INTO abono FROM public.abonos WHERE id = NEW.abono_id FOR UPDATE;
	SELECT * INTO nota FROM public.notas WHERE id = NEW.nota_id FOR UPDATE;

	IF abono.id IS NULL OR nota.id IS NULL THEN
		RAISE EXCEPTION 'No existe el abono o la nota indicada';
	END IF;
	IF abono.cliente_id <> nota.cliente_id THEN
		RAISE EXCEPTION 'El abono y la nota deben pertenecer al mismo cliente';
	END IF;

	SELECT coalesce(sum(monto_aplicado), 0) INTO total_aplicado_abono
	FROM public.aplicaciones_abonos
	WHERE abono_id = NEW.abono_id AND id <> NEW.id;
	IF total_aplicado_abono + NEW.monto_aplicado > abono.monto THEN
		RAISE EXCEPTION 'La aplicación excede el monto disponible del abono';
	END IF;

	SELECT coalesce(sum(monto_aplicado), 0) INTO total_aplicado_nota
	FROM public.aplicaciones_abonos
	WHERE nota_id = NEW.nota_id AND id <> NEW.id;
	total_abonado := nota.total_declarado - total_aplicado_nota;
	IF NEW.monto_aplicado > total_abonado THEN
		RAISE EXCEPTION 'La aplicación excede el saldo pendiente de la nota';
	END IF;

	RETURN NEW;
END;
$$;

DROP TRIGGER IF EXISTS trg_validar_aplicacion_abono ON public.aplicaciones_abonos;
CREATE TRIGGER trg_validar_aplicacion_abono
BEFORE INSERT OR UPDATE ON public.aplicaciones_abonos
FOR EACH ROW EXECUTE FUNCTION public.validar_aplicacion_abono();

ALTER TABLE public.usuarios_perfiles ENABLE ROW LEVEL SECURITY;
ALTER TABLE public.clientes ENABLE ROW LEVEL SECURITY;
ALTER TABLE public.productos ENABLE ROW LEVEL SECURITY;
ALTER TABLE public.notas ENABLE ROW LEVEL SECURITY;
ALTER TABLE public.detalle_notas ENABLE ROW LEVEL SECURITY;
ALTER TABLE public.imagenes_notas ENABLE ROW LEVEL SECURITY;
ALTER TABLE public.abonos ENABLE ROW LEVEL SECURITY;
ALTER TABLE public.aplicaciones_abonos ENABLE ROW LEVEL SECURITY;
ALTER TABLE public.facturas_preparadas ENABLE ROW LEVEL SECURITY;
ALTER TABLE public.factura_notas ENABLE ROW LEVEL SECURITY;
ALTER TABLE public.auditoria ENABLE ROW LEVEL SECURITY;

DROP POLICY IF EXISTS perfiles_consulta ON public.usuarios_perfiles;
CREATE POLICY perfiles_consulta ON public.usuarios_perfiles FOR SELECT TO authenticated
USING (usuario_id = auth.uid() OR public.agromg_role() = 'administrador');
DROP POLICY IF EXISTS perfiles_admin ON public.usuarios_perfiles;
CREATE POLICY perfiles_admin ON public.usuarios_perfiles FOR ALL TO authenticated
USING (public.agromg_role() = 'administrador') WITH CHECK (public.agromg_role() = 'administrador');

DROP POLICY IF EXISTS clientes_lectura ON public.clientes;
CREATE POLICY clientes_lectura ON public.clientes FOR SELECT TO authenticated USING (true);
DROP POLICY IF EXISTS clientes_edicion ON public.clientes;
CREATE POLICY clientes_edicion ON public.clientes FOR ALL TO authenticated
USING (public.agromg_role() IN ('administrador', 'capturista'))
WITH CHECK (public.agromg_role() IN ('administrador', 'capturista'));

DROP POLICY IF EXISTS productos_lectura ON public.productos;
CREATE POLICY productos_lectura ON public.productos FOR SELECT TO authenticated USING (true);
DROP POLICY IF EXISTS productos_edicion ON public.productos;
CREATE POLICY productos_edicion ON public.productos FOR ALL TO authenticated
USING (public.agromg_role() IN ('administrador', 'capturista'))
WITH CHECK (public.agromg_role() IN ('administrador', 'capturista'));

DROP POLICY IF EXISTS notas_lectura ON public.notas;
CREATE POLICY notas_lectura ON public.notas FOR SELECT TO authenticated USING (true);
DROP POLICY IF EXISTS notas_edicion ON public.notas;
CREATE POLICY notas_edicion ON public.notas FOR ALL TO authenticated
USING (public.agromg_role() IN ('administrador', 'capturista'))
WITH CHECK (public.agromg_role() IN ('administrador', 'capturista'));

DROP POLICY IF EXISTS detalle_notas_lectura ON public.detalle_notas;
CREATE POLICY detalle_notas_lectura ON public.detalle_notas FOR SELECT TO authenticated USING (true);
DROP POLICY IF EXISTS detalle_notas_edicion ON public.detalle_notas;
CREATE POLICY detalle_notas_edicion ON public.detalle_notas FOR ALL TO authenticated
USING (public.agromg_role() IN ('administrador', 'capturista'))
WITH CHECK (public.agromg_role() IN ('administrador', 'capturista'));

DROP POLICY IF EXISTS imagenes_notas_lectura ON public.imagenes_notas;
CREATE POLICY imagenes_notas_lectura ON public.imagenes_notas FOR SELECT TO authenticated USING (true);
DROP POLICY IF EXISTS imagenes_notas_edicion ON public.imagenes_notas;
CREATE POLICY imagenes_notas_edicion ON public.imagenes_notas FOR ALL TO authenticated
USING (public.agromg_role() IN ('administrador', 'capturista'))
WITH CHECK (public.agromg_role() IN ('administrador', 'capturista'));

DROP POLICY IF EXISTS abonos_lectura ON public.abonos;
CREATE POLICY abonos_lectura ON public.abonos FOR SELECT TO authenticated USING (true);
DROP POLICY IF EXISTS abonos_edicion ON public.abonos;
CREATE POLICY abonos_edicion ON public.abonos FOR ALL TO authenticated
USING (public.agromg_role() IN ('administrador', 'capturista'))
WITH CHECK (public.agromg_role() IN ('administrador', 'capturista'));

DROP POLICY IF EXISTS aplicaciones_lectura ON public.aplicaciones_abonos;
CREATE POLICY aplicaciones_lectura ON public.aplicaciones_abonos FOR SELECT TO authenticated USING (true);
DROP POLICY IF EXISTS aplicaciones_edicion ON public.aplicaciones_abonos;
CREATE POLICY aplicaciones_edicion ON public.aplicaciones_abonos FOR ALL TO authenticated
USING (public.agromg_role() IN ('administrador', 'capturista'))
WITH CHECK (public.agromg_role() IN ('administrador', 'capturista'));

DROP POLICY IF EXISTS facturas_preparadas_lectura ON public.facturas_preparadas;
CREATE POLICY facturas_preparadas_lectura ON public.facturas_preparadas FOR SELECT TO authenticated USING (true);
DROP POLICY IF EXISTS facturas_preparadas_edicion ON public.facturas_preparadas;
CREATE POLICY facturas_preparadas_edicion ON public.facturas_preparadas FOR ALL TO authenticated
USING (public.agromg_role() IN ('administrador', 'capturista'))
WITH CHECK (public.agromg_role() IN ('administrador', 'capturista'));

DROP POLICY IF EXISTS factura_notas_lectura ON public.factura_notas;
CREATE POLICY factura_notas_lectura ON public.factura_notas FOR SELECT TO authenticated USING (true);
DROP POLICY IF EXISTS factura_notas_edicion ON public.factura_notas;
CREATE POLICY factura_notas_edicion ON public.factura_notas FOR ALL TO authenticated
USING (public.agromg_role() IN ('administrador', 'capturista'))
WITH CHECK (public.agromg_role() IN ('administrador', 'capturista'));

DROP POLICY IF EXISTS auditoria_administrador ON public.auditoria;
CREATE POLICY auditoria_administrador ON public.auditoria FOR SELECT TO authenticated
USING (public.agromg_role() = 'administrador');
DROP POLICY IF EXISTS auditoria_edicion ON public.auditoria;
CREATE POLICY auditoria_edicion ON public.auditoria FOR INSERT TO authenticated
WITH CHECK (usuario_id = auth.uid() AND public.agromg_role() IN ('administrador', 'capturista'));

GRANT USAGE ON SCHEMA public TO authenticated;
GRANT SELECT, INSERT, UPDATE ON public.usuarios_perfiles TO authenticated;
GRANT SELECT, INSERT, UPDATE ON public.clientes, public.productos, public.notas, public.detalle_notas,
	public.imagenes_notas, public.abonos, public.aplicaciones_abonos, public.facturas_preparadas,
	public.factura_notas TO authenticated;
GRANT SELECT, INSERT ON public.auditoria TO authenticated;

COMMIT;
