

const baseReporte = "http://localhost:5220/api/Reporte";


export const reporteEmpresa = async (IdEmpresa: number): Promise<boolean> => {
    try {

        const urlReporte = baseReporte + "/IdEmpresa?IdEmpresa=" + IdEmpresa;
        //http://localhost:5220/api/Reporte?IdEmpresa=11
        //http://localhost:5220/api/Reporte/IdEmpresa?IdEmpresa=11
        //http://localhost:5220/api/Reporte/IdEmpresa?IdEmpresa=11
        //http://localhost:5220/api/Reporte/IdEmpresa?IdEmpresa=11

        console.log(urlReporte);
        const resp = await fetch(urlReporte, {
            method: "GET",
            headers: { "Content-Type": "application/json" }
        });
        if (!resp.ok)
            throw new Error("Error generando reporte");

        const data = await resp.json();

        const { FileName, ContentType, Base64 } = data;

        const byteChars = atob(Base64);
        const byteNumbers = new Array(byteChars.length);
        for (let i = 0; i < byteChars.length; i++) {
            byteNumbers[i] = byteChars.charCodeAt(i);
        }
        const byteArray = new Uint8Array(byteNumbers);
        const blob = new Blob([byteArray], { type: ContentType || "text/html" });

        const url = URL.createObjectURL(blob);
        const link = document.createElement("a");
        link.href = url;
        link.download = FileName || "report.html";
        document.body.appendChild(link);
        link.click();
        link.remove();
        URL.revokeObjectURL(url);
        return true;
    } catch (err) {
        console.error(err);
        alert("No se pudo generar el reporte.");
        return false;
    }
}
