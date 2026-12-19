import { z } from "zod";

export const projectSchema = z.object({
  name: z.string().trim().min(3, "Enter at least 3 characters"),
  description: z.string().trim().min(5, "Enter at least 5 characters"),
  type: z.string().min(1),
  frontend: z.string().min(1),
  backend: z.string().min(1),
  database: z.string().min(1),
  cloud: z.string().min(1),
  runtime: z.string().min(1),
});

export const resourceSchema = z.object({
  name: z.string().trim().min(3, "Enter at least 3 characters"),
  description: z.string().trim().min(5, "Enter at least 5 characters"),
  status: z.string().min(1),
  fields: z.record(z.string()),
});
