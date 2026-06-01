// services/apiService.ts
import { UIdeAxel } from "./axel";

const client = new UIdeAxel.Client("http://localhost:5213");

export const enviarCuenta = async (data: string) => {
  try {
    await client.cuenta(data);
    return { success: true };
  } catch (error) {
    if (UIdeAxel.ApiException.isApiException(error)) {
      console.error(`Error ${error.status}: ${error.response}`);
    }
    return { success: false, error };
  }
};
