import type { InputHTMLAttributes } from "react";

export interface TextInputProps extends InputHTMLAttributes<HTMLInputElement> {
  label: string;
  error?: string;
}

export function TextInput({
  label,
  error,
  id,
  className = "",
  ...props
}: TextInputProps) {
  const inputId = id ?? props.name;

  return (
    <div className={`tui-text-input ${className}`.trim()}>
      <label className="tui-text-input__label" htmlFor={inputId}>
        {label}
      </label>
      <input
        id={inputId}
        className="tui-text-input__field"
        aria-invalid={error ? true : undefined}
        {...props}
      />
      {error && <span className="tui-text-input__error">{error}</span>}
    </div>
  );
}
