// src/components/ui/alert.tsx
import { cn } from "@/lib/utils"

interface AlertProps extends React.HTMLAttributes<HTMLDivElement> {
  variant?: "default" | "destructive"
}

export function Alert({ className, variant = "default", ...props }: AlertProps) {
  return (

    <div
      role="alert"
      className={cn(
        "rounded-lg border p-4",
        {
          "bg-destructive/15 text-destructive border-destructive/50": variant === "destructive",
          "bg-background text-foreground": variant === "default",
        },
        className
      )}
      {...props}
    />
    
  )
}