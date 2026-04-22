export type ApiResponse<T> = {
    Estado: boolean; 
    Errores: string[]; 
    Data: T;
}; 