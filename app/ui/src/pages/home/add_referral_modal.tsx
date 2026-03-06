import {
  Button,
  Input,
  Modal,
  ModalBody,
  ModalContent,
  ModalFooter,
  ModalHeader,
  useDisclosure,
} from "@nextui-org/react";
import { useFetcher } from "react-router-dom";
import { AddUserIcon } from "../../components";
import { useEffect, useRef } from "react";

interface AddReferralModalProps {
  parentId?: number | null;
}

export function AddReferralModal({ parentId }: AddReferralModalProps) {
  const { isOpen, onOpen, onOpenChange, onClose } = useDisclosure();
  const fetcher = useFetcher<{ error?: string } | null>();
  const prevFetcherState = useRef(fetcher.state);

  useEffect(() => {
    if (prevFetcherState.current !== "idle" && fetcher.state === "idle" && fetcher.data === null) {
      onClose();
    }
    prevFetcherState.current = fetcher.state;
  }, [fetcher.state, fetcher.data, onClose]);

  return (
    <>
      <Button isIconOnly variant="flat" onPress={onOpen} title="Add agent">
        <AddUserIcon />
      </Button>
      <Modal isOpen={isOpen} onOpenChange={onOpenChange} placement="top-center">
        <ModalContent>
          {(onCloseModal) => (
            <fetcher.Form method="POST">
              <ModalHeader className="flex justify-center">New Agent</ModalHeader>
              <ModalBody>
                {parentId != null && (
                  <input type="hidden" name="parentId" value={parentId} />
                )}

                <fieldset className="flex flex-col gap-4">
                  <legend className="font-semibold mb-4">Personal Information</legend>
                  <div className="flex gap-4">
                    <Input name="firstName" label="First name" isRequired />
                    <Input name="lastName" label="Last name" isRequired />
                  </div>
                  <Input name="phone" label="Phone" isRequired />
                </fieldset>

                <fieldset className="flex flex-col gap-4">
                  <legend className="font-semibold mb-4">Access Details</legend>
                  <Input name="username" label="Username" isRequired />
                  <div className="flex gap-4">
                    <Input name="password" label="Password" type="password" isRequired />
                    <Input name="confirmPassword" label="Confirm Password" type="password" isRequired />
                  </div>
                </fieldset>

                {fetcher.data?.error && (
                  <p className="text-red-500 text-sm text-center">{fetcher.data.error}</p>
                )}
              </ModalBody>
              <ModalFooter>
                <Button color="danger" variant="flat" onPress={onCloseModal}>
                  Close
                </Button>
                <Button color="primary" type="submit" isLoading={fetcher.state !== "idle"}>
                  Save
                </Button>
              </ModalFooter>
            </fetcher.Form>
          )}
        </ModalContent>
      </Modal>
    </>
  );
}
