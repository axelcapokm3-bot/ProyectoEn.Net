import React, { useState } from "react";
import { enviarCuenta } from "./ServicioDeComunicacion";

export const FormularioCuenta = () => {
  const [dato, setDato] = useState("");
  const [loading, setLoading] = useState(false);
  const [status, setStatus] = useState<{
    type: "success" | "error";
    msg: string;
  } | null>(null);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setStatus(null);

    const result = await enviarCuenta(dato);

    if (result.success) {
      setStatus({ type: "success", msg: "¡Cuenta procesada correctamente!" });
      setDato("");
    } else {
      setStatus({
        type: "error",
        msg: "Hubo un error al conectar con el servidor.",
      });
    }
    setLoading(false);
  };

  return (
    <div className="flex justify-center items-center min-h-[400px] bg-gray-50 p-4">
      <div className="w-full max-w-md bg-white rounded-2xl shadow-xl p-8 border border-gray-100 transition-all hover:shadow-2xl">
        <h2 className="text-2xl font-extrabold text-gray-800 mb-6 flex items-center gap-2">
          <span className="w-2 h-8 bg-blue-600 rounded-full"></span>
          Gestión de Cuenta
        </h2>

        <form onSubmit={handleSubmit} className="space-y-5">
          <div>
            <label className="block text-sm font-semibold text-gray-600 mb-1">
              Nombre de la Cuenta
            </label>
            <input
              type="text"
              value={dato}
              onChange={(e) => setDato(e.target.value)}
              placeholder="Ej: Cuenta de Ahorros"
              className="w-full px-4 py-3 rounded-xl border border-gray-200 outline-none focus:ring-2 focus:ring-blue-500 focus:border-transparent transition-all placeholder:text-gray-400"
              required
            />
          </div>

          <button
            type="submit"
            disabled={loading}
            className={`w-full py-3 rounded-xl font-bold text-white shadow-lg transform transition-all active:scale-95 ${
              loading
                ? "bg-gray-400 cursor-not-allowed"
                : "bg-blue-600 hover:bg-blue-700 hover:-translate-y-1"
            }`}
          >
            {loading ? (
              <span className="flex justify-center items-center gap-2">
                <svg
                  className="animate-spin h-5 w-5 text-white"
                  viewBox="0 0 24 24"
                ></svg>
                Procesando...
              </span>
            ) : (
              "Confirmar Registro"
            )}
          </button>
        </form>

        {status && (
          <div
            className={`mt-6 p-4 rounded-xl text-sm font-medium animate-fade-in ${
              status.type === "success"
                ? "bg-green-50 text-green-700 border border-green-100"
                : "bg-red-50 text-red-700 border border-red-100"
            }`}
          >
            {status.msg}
          </div>
        )}
      </div>
    </div>
  );
};
