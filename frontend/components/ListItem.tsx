import { ReactNode } from "react";

type ListItemProps = {
  title: string;
  subtitle?: string;
  badge?: string;
  rightContent?: ReactNode;
};

export default function ListItem({ title, subtitle, badge, rightContent }: ListItemProps) {
  return (
    <li className="list-item">
      <div>
        <div className="list-item-title">
          {title}
          {badge ? <span className="badge">{badge}</span> : null}
        </div>
        {subtitle ? <div className="list-item-subtitle">{subtitle}</div> : null}
      </div>
      {rightContent ? <div>{rightContent}</div> : null}
    </li>
  );
}
