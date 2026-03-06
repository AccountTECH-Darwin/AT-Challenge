import agentController from "../../controllers/agent-controller";
import type { FlatAgent, AgentReferral } from "../../models";

function buildTree(agents: FlatAgent[]): AgentReferral[] {
  const map = new Map<number, AgentReferral>();

  for (const a of agents) {
    map.set(a.id, {
      id:        a.id,
      parentId:  a.parentId,
      fullName:  `${a.firstName} ${a.lastName}`,
      username:  a.username,
      phone:     a.phoneNumber,
      status:    a.status,
      referrals: [],
    });
  }

  const roots: AgentReferral[] = [];
  for (const [, node] of map) {
    if (node.parentId === null) {
      roots.push(node);
    } else {
      const parent = map.get(node.parentId);
      if (parent) {
        parent.referrals.push(node);
      } else {
        roots.push(node); // orphan — promote to root
      }
    }
  }

  return roots;
}

export async function homeLoader() {
  const flat = await agentController.getAll();
  return buildTree(flat);
}