# Lifecycle

`Nexyl.Core.Lifecycle.NexylLifecycle` keeps code correct when Unity enters Play mode **without domain reload** (Enter Play Mode Options). Without a domain reload, static fields keep their values between Play sessions. Every piece of mutable static state must therefore register a reset.

## Register a reset

```csharp
using Nexyl.Core.Lifecycle;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// The reset is registered with NexylLifecycle, so tell the Unity analyzers (UAL0010) not to add their own.
[NoAutoStaticsCleanup]
internal static class RecentItems
{
    private static readonly System.Collections.Generic.List<string> Items = new System.Collections.Generic.List<string>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Register() => NexylLifecycle.RegisterReset("MyGame.RecentItems", Items.Clear);
}
```

- **Resets** run on every Play mode entry and once at player start (`RuntimeInitializeLoadType.SubsystemRegistration`).
- **Code-unloading callbacks** (`RegisterCodeUnloading`) run before a code reload, in reverse registration order. Use them to flush buffers and to clear caches that hold `Type`, `MemberInfo` or `UnityEngine.Object` references.
  They run through the Unity Lifecycle Management API (`OnCodeUnloading`).
- Registering the same owner again replaces its callback, so registering on every load is safe.
- A callback that throws does not stop the other callbacks. It is reported as an error (see below).

## Diagnostics

### NXL0101

A reset callback threw an exception. The other resets still ran, but the owner's static state may not be reset. Fix the callback so that it does not throw. The Console message names the owner and includes the exception.

### NXL0102

A code-unloading callback threw an exception before a code reload. Buffers may not have been flushed. Fix the callback so that it does not throw.
