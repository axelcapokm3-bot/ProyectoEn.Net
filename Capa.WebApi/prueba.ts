import { UIdeAxel } from "./axel.ts";

// 1. Apuntamos a la base del servidor, NO al HTML de swagger
const api = new UIdeAxel.Client("http://localhost:5213");

async function probarConexion() {
  try {
    console.log("🚀 Intentando conectar con la API...");

    // 2. Llamamos al método como función (con paréntesis)
    // Verifica en axel.ts si el método se llama cuentaAll, getCuenta, etc.
    const resultado = await api.cuenta;

    console.log("✅ ¡Éxito! Datos recibidos:");
    console.table(resultado); // console.table se ve genial para listas de datos
  } catch (error) {
    console.error("❌ Error al conectar. Verifica si:");
    console.error("- La API de .NET está corriendo en el puerto 5213.");
    console.error("- El CORS está habilitado en tu Program.cs de .NET.");
    console.error("Detalle del error:", error);
  }
}

probarConexion();
