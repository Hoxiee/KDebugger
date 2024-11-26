using System.Runtime.CompilerServices;
using NiDebugger;

#if NI_DEBUGGER_DEV
[assembly: InternalsVisibleTo(Constants.Assembly.Unity.RUNTIME)]
[assembly: InternalsVisibleTo(Constants.Assembly.Unity.EDITOR)]
#endif

[assembly: InternalsVisibleTo(Constants.Assembly.Internal.EDITOR)]

[assembly: InternalsVisibleTo(Constants.Assembly.RUNTIME)]
[assembly: InternalsVisibleTo(Constants.Assembly.EDITOR)]