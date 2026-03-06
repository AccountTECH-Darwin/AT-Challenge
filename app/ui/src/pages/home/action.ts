import { ActionFunctionArgs } from "react-router-dom";
import agentController from "../../controllers/agent-controller";

export async function homeAction({ request }: ActionFunctionArgs) {
  const formData = await request.formData();
  const _action = formData.get("_action") as string | null;

  if (_action === "deleteAgent") {
    const id = Number(formData.get("id"));
    await agentController.delete(id);
    return null;
  }

  // Default: create agent
  const firstName       = formData.get("firstName") as string;
  const lastName        = formData.get("lastName") as string;
  const phoneNumber     = formData.get("phone") as string;
  const username        = formData.get("username") as string;
  const password        = formData.get("password") as string;
  const confirmPassword = formData.get("confirmPassword") as string;
  const parentIdStr     = formData.get("parentId") as string | null;
  const parentId        = parentIdStr ? Number(parentIdStr) : null;

  try {
    await agentController.create({
      firstName,
      lastName,
      phoneNumber,
      username,
      password,
      confirmPassword,
      parentId,
    });
    return null;
  } catch (err) {
    return { error: err instanceof Error ? err.message : "Failed to create agent" };
  }
}
