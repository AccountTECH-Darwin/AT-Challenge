import { ActionFunctionArgs, redirect } from "react-router-dom";
import authController from "../../controllers/auth-controller";

export async function loginAction({ request }: ActionFunctionArgs) {
  const formData = await request.formData();
  const username = formData.get("username") as string;
  const password = formData.get("password") as string;

  try {
    await authController.login(username, password);
    return redirect("/home");
  } catch (err) {
    return { error: err instanceof Error ? err.message : "Login failed" };
  }
}
