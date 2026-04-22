import { SucursalDto } from "./../models/sucursales";
import { ApiResponse } from "../responses";
import { handleResponse } from "./handle";

const base = "http://localhost:5220/api/Sucursales";

export const getAll = async (IdEmpresa: number): Promise<SucursalDto[]> => {
    const url = `${base}/${IdEmpresa}/sucursales`;
    const res = await fetch(url); const api = await handleResponse<ApiResponse<string>>(res);
    const jsonString = api.Data; if (!jsonString) return [];
    const parsed = JSON.parse(jsonString) as SucursalDto[];
    return parsed;
};

export const create = async (idEmpresa: number, payload: SucursalDto): Promise<SucursalDto> => {
    const url = `${base}`;
    console.log(url);
    payload.IdEmpresa = idEmpresa;
    const res = await fetch(url, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(payload),
    });
    if (!res.ok) throw new Error(await res.text());
    return res.json();
};
