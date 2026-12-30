# U-TIME-CONTROL · S · queued (Time domain)
What: the floating time control (`WallTime/Runtime/Control/Screen/TimeControl.uss`, `.time-control*`) is rebuilt from kit parts only (chip + panel from the kit, layout through kit skeleton), so the three domain classes go away. Owner doc: `proj_guides/domains/time/_time.md`.
Carried allowance (approved in U-KIT-LAYERS-2 K0, 30 Dec; was in the removed C3 slice file — layout only, until this round removes it):
New UI class allowed: time-control, time-control-entry, time-control-root
Acceptance: kit_lint green with this line deleted; prints of the control in the 4 looks next to the Time mockup.
