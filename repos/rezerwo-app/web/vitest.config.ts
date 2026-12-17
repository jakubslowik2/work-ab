import { defineConfig } from "vitest/config";
import { fileURLToPath } from "node:url";

const fromRoot = (path: string) => fileURLToPath(new URL(path, import.meta.url));
export default defineConfig({
  resolve: {
    // Resolve workspace sources in the current copy, including Stryker's sandbox.
    alias: {
      "@rezerwo/api-client": fromRoot("./packages/api-client/src/index.ts"),
      "@rezerwo/date-utils": fromRoot("./packages/date-utils/src/index.ts"),
      "@rezerwo/ui/src/theme.css": fromRoot("./packages/ui/src/theme.css"),
      "@rezerwo/ui": fromRoot("./packages/ui/src/index.tsx"),
    },
  },
  test: { environment: "jsdom", setupFiles: [fromRoot("./apps/booking/__tests__/setup.ts")] },
});
