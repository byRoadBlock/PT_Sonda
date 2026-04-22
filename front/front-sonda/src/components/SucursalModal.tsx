import React, { useEffect, useState } from "react";
import { EmpresaDto } from "../models/empresa";
import { SucursalDto } from "../models/sucursales";


type Props = {
    empresa: EmpresaDto | null;
    open: boolean;
    onClose: () => void;
    onSaved?: () => void;
    api: {
        getAll: (empresaId: number) => Promise<SucursalDto[]>;
        create: (empresaId: number, payload: SucursalDto) => Promise<SucursalDto>;
    };
};

export default function SucursalModal({ empresa, open, onClose, onSaved, api }: Props) {
    const [loading, setLoading] = useState(false);
    const [sucursales, setSucursales] = useState<SucursalDto[]>([]);
    const [form, setForm] = useState<SucursalDto>({ IdEmpresa: empresa?.IdEmpresa ?? 0, NombreSucursal: "", Ciudad: "", InformacionAdicional: "" });

    useEffect(() => {
        if (!open || !empresa) return;
        setLoading(true);
        api.getAll(empresa.IdEmpresa!)
            .then(data => setSucursales(data))
            .catch(err => { console.error(err); alert("Error cargando sucursales"); })
            .finally(() => setLoading(false));
    }, [open, empresa]);

    useEffect(() => {
        if (!open) {
            setForm({ IdEmpresa: empresa?.IdEmpresa ?? 0, NombreSucursal: "", Ciudad: "", InformacionAdicional: "" });
            setSucursales([]);
        }
    }, [open]);

    if (!open || !empresa) return null;

    const submit = async (e: React.FormEvent) => {
        e.preventDefault();
        try {
            setLoading(true);
            await api.create(empresa.IdEmpresa!, form);
            setForm({ IdEmpresa: empresa?.IdEmpresa ?? 0, NombreSucursal: "", Ciudad: "", InformacionAdicional: "" });
            // recarga lista
            const data = await api.getAll(empresa.IdEmpresa!);
            setSucursales(data);
            onSaved?.();
        } catch (err) {
            console.error(err);
            alert("Error creando sucursal");
        } finally {
            setLoading(false);
        }
    };

    return (
        <div className="modal-overlay" onClick={onClose}>
            <div className="modal-card" onClick={e => e.stopPropagation()}>
                <h3>Sucursales de {empresa.NombreEmpresa}</h3>

                <form onSubmit={submit} style={{ marginBottom: 12 }}>
                    <div className="form-row">
                        <input className="form-control" placeholder="Nombre sucursal" value={form.NombreSucursal}
                            onChange={e => setForm({ ...form, NombreSucursal: e.target.value })} required />
                        <input className="form-control" placeholder="Ciudad" value={form.Ciudad ?? ""}
                            onChange={e => setForm({ ...form, Ciudad: e.target.value })} />
                        <input className="form-control" placeholder="Información adicional(cant.t, metros, horario)" value={form.InformacionAdicional ?? ""}
                            onChange={e => setForm({ ...form, InformacionAdicional: e.target.value })} />
                    </div>
                    <div style={{ display: "flex", gap: 8, justifyContent: "flex-end" }}>
                        <button type="button" className="btn btn-secondary" onClick={onClose}>Cerrar</button>
                        <button type="submit" className="btn btn-primary" disabled={loading}>{loading ? "Guardando..." : "Agregar"}</button>
                    </div>
                </form>

                <div>
                    <h4 style={{ marginTop: 8 }}>Lista de sucursales</h4>
                    {loading && <div>Cargando...</div>}
                    {!loading && sucursales.length === 0 && <div>No hay sucursales</div>}
                    {!loading && sucursales.length > 0 && (
                        <table className="table">
                            <thead>
                                {/* <th>ID Empresa</th> */}
                                <tr><th>ID Sucursal</th><th>Nombre</th><th>Ciudad</th><th>Información adicional</th></tr>
                            </thead>
                            <tbody>
                                {sucursales.map(s => (
                                    <tr key={s.IdSucursal}>
                                        <td>{s.IdSucursal}</td>
                                        {/* <td>{s.IdEmpresa}</td> */}
                                        <td>{s.NombreSucursal}</td>
                                        <td>{s.Ciudad}</td>
                                        <td>{s.InformacionAdicional}</td>
                                    </tr>
                                ))}
                            </tbody>
                        </table>
                    )}
                </div>
            </div>
        </div>
    );
}
