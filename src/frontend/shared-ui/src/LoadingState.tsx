export interface LoadingStateProps {
  message?: string;
}

export function LoadingState({ message = "Loading…" }: LoadingStateProps) {
  return (
    <div className="tui-loading" role="status">
      <div className="tui-loading__spinner" aria-hidden="true" />
      <span>{message}</span>
    </div>
  );
}
