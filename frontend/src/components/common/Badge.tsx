interface BadgeProps {
  label: string;
  variant?: "green" | "red" | "yellow" | "blue" | "gray";
}

const variants = {
  green: "bg-emerald-500/10 text-emerald-400",
  red: "bg-red-500/10 text-red-400",
  yellow: "bg-yellow-500/10 text-yellow-400",
  blue: "bg-blue-500/10 text-blue-400",
  gray: "bg-gray-500/10 text-gray-400",
};

const Badge = ({ label, variant = "gray" }: BadgeProps) => {
  return (
    <span
      className={`inline-flex items-center px-2 py-0.5 rounded text-xs font-medium ${variants[variant]}`}
    >
      {label}
    </span>
  );
};

export default Badge;
