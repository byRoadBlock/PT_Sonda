import React, { useEffect, useState } from "react";
import { EmpresaDto } from "./models/empresa";
import { SucursalDto } from "./models/sucursales";
import { getAll, createEmpresa, updateEmpresa, deleteEmpresa } from "./api/empresa-service";
// import { getAll, createEmpresa, updateEmpresa, deleteEmpresa } from "./api/axios-service";
import EmpresaTable from "./components/EmpresaTable"
import SucursalModal from "./components/SucursalModal";
import * as sucursalApi from "./api/sucursal-service";
import * as descarga from "./api/reporte-service";

export default function App() {
  const [empresas, setEmpresas] = useState<EmpresaDto[]>([]);
  const [sucursalModalOpen, setSucursalModalOpen] = useState(false);
  const [selectedEmpresa, setSelectedEmpresa] = useState<EmpresaDto | null>(null);
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [editing, setEditing] = useState<EmpresaDto | null>(null);
  const [form, setForm] = useState<EmpresaDto>({ NombreEmpresa: "" });
  const [page, setPage] = useState(1);
  const pageSize = 10;

  const load = async () => {
    const result = await getAll();
    console.table(result);
    setEmpresas(result);
  };

  useEffect(() => { load(); }, []);

  const onSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (editing?.IdEmpresa) {
      await updateEmpresa(editing.IdEmpresa, form);
      setEditing(null);
    } else {
      await createEmpresa(form);
    }
    setForm({ NombreEmpresa: "" });
    await load();
  };

  const onEdit = (emp: EmpresaDto) => {
    setEditing(emp);
    setForm(emp);
    setIsModalOpen(true);
  };

  const onSucursales = (empresa: EmpresaDto) => {
    setSelectedEmpresa(empresa);
    setSucursalModalOpen(true);
  };

  const onDelete = async (IdEmpresa?: number) => {
    if (!IdEmpresa) return;
    if (!window.confirm("Eliminar empresa?")) return;
    await deleteEmpresa(IdEmpresa);
    await load();
  };


  const onReporteTrabajadores = (IdEmpresa?: number) => {
    
    if (IdEmpresa) {
      descarga.reporteEmpresa(IdEmpresa);
      alert("Reporte generado exitosamente.");
    }
  };


  return (


    <div className="container" style={{ padding: 20 }}>
      <h1>Mantenedor de Empresas</h1>
      <h3>Gestión de Empresas</h3>

      <button className="btn btn-primary" onClick={() => { setEditing(null); setForm({ NombreEmpresa: "" }); setIsModalOpen(true); }}>
        Nueva Empresa
      </button>
      <br></br>
      <hr></hr>

      {isModalOpen && (
        <div className="modal-overlay" style={{
          position: "fixed", inset: 0, display: "flex", alignItems: "center", justifyContent: "center",
          background: "rgba(0,0,0,0.5)", zIndex: 1000
        }}>
          <div className="modal-card" style={{ background: "white", padding: 20, borderRadius: 6, minWidth: 320 }}>
            <h2>{editing ? "Editar Empresa" : "Crear Empresa"}</h2>
            <form onSubmit={async (e) => { e.preventDefault(); await onSubmit(e); setIsModalOpen(false); }}>
              <div className="form-row">
                <input className="form-control" placeholder="Nombre" value={form.NombreEmpresa} onChange={e => setForm({ ...form, NombreEmpresa: e.target.value })} required />
                <input className="form-control"  placeholder="Rut Empresa" value={form.RutEmpresa ?? ""} onChange={e => setForm({ ...form, RutEmpresa: e.target.value })} />
                <input className="form-control"  placeholder="Estado" value={form.Estado ?? ""} onChange={e => setForm({ ...form, Estado: e.target.value })} />

              </div>
              <div style={{ marginTop: 10 }}>
                <button type="submit" className="btn btn-primary">{editing ? "Actualizar" : "Crear"}</button>
                <button type="button" className="btn btn-secondary" onClick={() => { setIsModalOpen(false); setEditing(null); setForm({ NombreEmpresa: "" }); }}>Cancelar</button>
              </div>
            </form>
          </div>
        </div>
      )}

      <EmpresaTable
        empresas={empresas}
        onEdit={onEdit}
        onSucursales={onSucursales}
        onDelete={onDelete}
        onReporteTrabajadores={onReporteTrabajadores}
        page={page}
        pageSize={pageSize}
        onPageChange={setPage} />

      <SucursalModal
        empresa={selectedEmpresa}
        open={sucursalModalOpen}
        onClose={() => setSucursalModalOpen(false)}
        onSaved={() => { }}
        api={{
          getAll: (IdEmpresa: number) => sucursalApi.getAll(IdEmpresa), 
          create: (IdEmpresa: number, payload: SucursalDto) => sucursalApi.create(IdEmpresa, payload),
        }}
      />

    </div >

  );
}
