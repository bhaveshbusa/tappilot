export interface PageHeaderProps {
  title: string;
  subtitle?: string;
}

export function PageHeader({ title, subtitle }: PageHeaderProps) {
  return (
    <header className="tui-page-header">
      <h1 className="tui-page-header__title">{title}</h1>
      {subtitle && <p className="tui-page-header__subtitle">{subtitle}</p>}
    </header>
  );
}
