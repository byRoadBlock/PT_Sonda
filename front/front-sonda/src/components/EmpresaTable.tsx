import React from "react";
import { EmpresaDto }  from "../models/empresa"

type Props = {
    empresas: EmpresaDto[];
    onEdit: (e: EmpresaDto) => void;
    onDelete: (id?: number) => void;
    onSucursales: (e: EmpresaDto) => void;
    onReporteTrabajadores: (id?: number) => void;
    page: number;
    pageSize: number;
    onPageChange: (p: number) => void;
};

export default function EmpresaTable({ empresas, onEdit, onSucursales, onReporteTrabajadores, onDelete, page, pageSize, onPageChange }: Props) {
    
    const start = (page - 1) * pageSize;
    const pageItems = empresas.slice(start, start + pageSize);
    const totalPages = Math.max(1, Math.ceil(empresas.length / pageSize));

    return (
        <div>
            <table className="table" style={{ width: "100%", borderCollapse: "collapse" }}>
                <thead>
                    <tr>
                        <th style={{ border: "1px solid #ddd", padding: 8 }}>ID</th>
                        <th style={{ border: "1px solid #ddd", padding: 8 }}>Nombre</th>
                        <th style={{ border: "1px solid #ddd", padding: 8 }}>Rut</th>
                        <th style={{ border: "1px solid #ddd", padding: 8 }}>Estado</th>
                        <th style={{ border: "1px solid #ddd", padding: 8 }}>Acciones</th>
                    </tr>
                </thead>
                <tbody>
                    {pageItems.map(e => (
                        <tr key={e.IdEmpresa}>
                            <td style={{ border: "1px solid #eee", padding: 8 }}>{e.IdEmpresa}</td>
                            <td style={{ border: "1px solid #eee", padding: 8 }}>{e.NombreEmpresa}</td>
                            <td style={{ border: "1px solid #eee", padding: 8 }}>{e.RutEmpresa}</td>
                            <td style={{ border: "1px solid #eee", padding: 8 }}>{e.Estado}</td>
                            <td style={{ border: "1px solid #eee", padding: 8 }}>
                                <button className="btn btn-secondary" onClick={() => onEdit(e)}>Editar</button>{" "}
                                <button className="btn btn-secondary" onClick={() => onSucursales(e)}>Sucursales</button>{" "}
                                <button className="btn btn-danger" onClick={() => onDelete(e.IdEmpresa)}>Eliminar</button>
                                <button className="btn btn-primary" onClick={() => onReporteTrabajadores(e.IdEmpresa)}>Reporte Trabajadores</button>
                            </td>
                        </tr>
                    ))}
                    {pageItems.length === 0 && (
                        <tr>
                            <td colSpan={5} style={{ textAlign: "center", padding: 12 }}>No hay empresas</td>
                        </tr>
                    )}
                </tbody>
            </table>

            <div style={{ marginTop: 12, display: "flex", justifyContent: "space-between", alignItems: "center" }}>
                <div>Mostrando {start + 1} - {Math.min(start + pageSize, empresas.length)} de {empresas.length}</div>
                <div>
                    <button onClick={() => onPageChange(Math.max(1, page - 1))} disabled={page <= 1}>Anterior</button>
                    <span style={{ margin: "0 8px" }}>{page} / {totalPages}</span>
                    <button onClick={() => onPageChange(Math.min(totalPages, page + 1))} disabled={page >= totalPages}>Siguiente</button>
                </div>
            </div>
        </div>
    );
}
