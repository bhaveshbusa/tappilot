import { Component, ErrorInfo, ReactNode } from "react";
import { ErrorState } from "shared-ui";

interface Props {
  children: ReactNode;
  remoteName?: string;
}

interface State {
  hasError: boolean;
  message: string;
}

export class RemoteErrorBoundary extends Component<Props, State> {
  constructor(props: Props) {
    super(props);
    this.state = { hasError: false, message: "" };
  }

  static getDerivedStateFromError(error: Error): State {
    return {
      hasError: true,
      message: error.message,
    };
  }

  componentDidCatch(error: Error, info: ErrorInfo) {
    console.error("Remote module failed to load:", error, info);
  }

  render() {
    if (this.state.hasError) {
      const remote = this.props.remoteName ?? "remote module";
      return (
        <ErrorState
          title={`Unable to load ${remote}`}
          message={`The ${remote} could not be loaded. Make sure the remote MFE is running (onboarding on port 5174, spend on port 5175), then refresh the page. (${this.state.message})`}
        />
      );
    }

    return this.props.children;
  }
}
