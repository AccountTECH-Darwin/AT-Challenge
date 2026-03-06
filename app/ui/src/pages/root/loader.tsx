import { LoaderFunctionArgs, redirect } from "react-router-dom";
import authController from "../../controllers/auth-controller";

export async function rootLoader({ request: _ }: LoaderFunctionArgs) {
  const agent = await authController.me();
  const isAuthenticated = agent !== null;

  const pathname = new URL(_.url).pathname;

  if (!isAuthenticated && pathname !== "/login") {
    return redirect("/login");
  }

  if (isAuthenticated && (pathname === "/login" || pathname === "/")) {
    return redirect("/home");
  }

  return null;
}
