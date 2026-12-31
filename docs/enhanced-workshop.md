# Enhanced workshop (companion backend API v1)

The Workshop entry in the sidebar opens the local backend's Enhanced workshop in the system browser. It probes the launcher's existing local endpoint for the exact API identity and version first. It never changes backend settings, starts or downloads a backend, follows a probe redirect, or opens a remote host.

A compatible Core-Backend checkout is required. On an older backend the entry explains the missing API. The workshop is a separate original Signal Circuit content designer, not a live game editor. Changes are saved only when explicitly requested in the browser.

The companion Core-Backend change should be tested first. Run the existing launcher build/test workflow on Windows, then check the entry on a throwaway local backend using a non-production port. Test no-backend, remote-backend, older-backend and compatible-backend cases. No game launch is necessary.
