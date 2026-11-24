import type { AuthUser } from "./auth";
import type { Env } from "./result";

export type AppEnv = {
  Bindings: Env;
  Variables: { user: AuthUser };
};
