export
    async function handleResponse<T>(res: Response): Promise<T> {
    if (!res.ok) {
        const txt = await res.text();
        throw new Error(txt || res.statusText);
    } return res.json() as Promise<T>;
}
