import { Button } from "@nextui-org/react";
import { useSubmit } from "react-router-dom";
import {
  CellProps,
  DeleteIcon,
  DetailProps,
  EyeIcon,
  NormalizeData,
  Table,
  TableColumn,
} from "../../components";
import { AgentReferral } from "../../models";
import { AddReferralModal } from "./add_referral_modal";

interface ReferralTableProps {
  data: AgentReferral[];
}

export function ReferralTable({ data }: ReferralTableProps) {
  const submit = useSubmit();

  function ActionCell({ dataItem, rowIndex, onChange }: CellProps<AgentReferral>) {
    const handleView = () => {
      onChange({
        rowIndex,
        field: "_detail" as Extract<keyof NormalizeData<AgentReferral>, string>,
        value: !dataItem._detail,
      });
    };

    const handleDelete = () => {
      const formData = new FormData();
      formData.append("_action", "deleteAgent");
      formData.append("id", String(dataItem.id));
      submit(formData, { method: "POST" });
    };

    return (
      <>
        <Button className="mr-2" variant="flat" isIconOnly onPress={handleView}>
          <EyeIcon />
        </Button>
        <span className="mr-2 inline-flex">
          <AddReferralModal parentId={dataItem.id} />
        </span>
        <Button variant="flat" isIconOnly onPress={handleDelete}>
          <DeleteIcon />
        </Button>
      </>
    );
  }

  function DetailView({ dataItem }: DetailProps<AgentReferral>) {
    if (!dataItem.referrals.length) {
      return (
        <p className="text-sm text-default-400 text-left pl-4 py-2">
          No referrals yet
        </p>
      );
    }
    return (
      <div className="text-left w-full pl-6 py-2">
        <ReferralTable data={dataItem.referrals} />
      </div>
    );
  }

  const columns: TableColumn<AgentReferral>[] = [
    { field: "fullName", title: "NAMES" },
    { field: "username", title: "USERNAME" },
    { field: "phone", title: "PHONE" },
    { field: "status", title: "STATUS" },
    { title: "ACTIONS", cell: ActionCell },
  ];

  return (
    <Table
      columns={columns}
      data={data}
      dataItemKey="id"
      detail={DetailView}
    />
  );
}
