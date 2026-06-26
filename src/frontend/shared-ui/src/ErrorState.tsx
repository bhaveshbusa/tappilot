export interface ErrorStateProps {
  title?: string;
  message: string;
}

export function ErrorState({
  title = "Something went wrong",
  message,
}: ErrorStateProps) {
  return (
    <div className="tui-error" role="alert">
      <h2 className="tui-error__title">{title}</h2>
      <p className="tui-error__message">{message}</p>
    </div>
  );
}
