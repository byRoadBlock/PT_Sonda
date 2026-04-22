import { EmpresaDto } from "../models/empresa";
import { ApiResponse } from "../responses";
import { handleResponse } from "./handle";

const baseFetch = "http://localhost:5220/api/Empresa";


export const getAll = async (): Promise<EmpresaDto[]> => {
    const res = await fetch(baseFetch); const api = await handleResponse<ApiResponse<string>>(res);
    const jsonString = api.Data; if (!jsonString) return [];
    const parsed = JSON.parse(jsonString) as EmpresaDto[]; 
    return parsed;
};

export const getById = (IdEmpresa: number) => fetch(`${baseFetch}/${IdEmpresa}`).then(res => handleResponse<EmpresaDto>(res));
export const createEmpresa = (payload: EmpresaDto) =>
    fetch(baseFetch, { method: "POST", headers: { "Content-Type": "application/json" }, body: JSON.stringify(payload) })
        .then(res => handleResponse<EmpresaDto>(res));
export const updateEmpresa = (IdEmpresa: number, payload: EmpresaDto) =>
    fetch(`${baseFetch}/${IdEmpresa}`, { method: "PUT", headers: { "Content-Type": "application/json" }, body: JSON.stringify(payload) })
        .then(res => handleResponse<EmpresaDto>(res));
export const deleteEmpresa = (IdEmpresa: number) =>
    fetch(`${baseFetch}/${IdEmpresa}`, { method: "DELETE" }).then(res => handleResponse<void>(res));
