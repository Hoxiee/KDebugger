# Third-Party Licenses and Modifications

This project uses third-party open-source libraries that have been modified to work exclusively with NiDebugger. The modifications made to these libraries are extensive and may render them incompatible with their original versions. The modified libraries are tightly integrated with NiDebugger and cannot function as standalone components.

All third-party libraries are in the `NiDebugger.Internal` assembly, all namespaces start with `NiDebugger.Internal.`, and all GUIDs are regenerated to avoid potential conflicts when these libraries are present in the project.

All modified libraries retain their original license, the MIT License, unless stated otherwise. Below is a summary of the original libraries used, their licenses, and the modifications made.

---

## Ni-Essentials
Repository: https://github.com/HoSHIZA/Ni-Essentials
License: MIT License
Copyright (c) HoSHIZA

### Modifications Made:
- Namespace changed from `NiGames.Essentials` to `NiDebugger.Internal.Essentials` to prevent conflicts with original library.

The original library is not usable without NiDebugger, and vice versa. Compatibility with the unmodified version is not guaranteed.

---

## Ni-Extensions
Repository: https://github.com/HoSHIZA/Ni-Extensions
License: MIT License
Copyright (c) HoSHIZA

### Modifications Made:
- Namespace changed from `NiGames.Extensions` to `NiDebugger.Internal.Extensions` to prevent conflicts with original library.

The original library is not usable without NiDebugger, and vice versa. Compatibility with the unmodified version is not guaranteed.

---

## NanoTween
Repository: https://github.com/HoSHIZA/NanoTween
License: MIT License
Copyright (c) HoSHIZA

The library is customized for each project separately using a special configurator in the repository. Compatibility with other versions is not guaranteed.

---

## VContainer (Dependency Injection Framework)
Repository: https://github.com/hadashiA/VContainer
License: MIT License
Copyright (c) hadashiA

### Modifications Made:
- Integrated VContainer's dependency resolution to work exclusively with NiDebugger's internal architecture.
- Introduced custom dependency lifetimes to support runtime injection and debugging of component dependencies.
- Namespace changed from `VContainer` to `NiDebugger.Internal.VContainer` to avoid conflicts with any other versions of VContainer present in the project.

The library has been significantly restructured to work specifically within the NiDebugger environment and is not compatible with other versions of VContainer.

---

## Unity-Theme System
Repository: https://github.com/IvanMurzak/Unity-Theme
License: MIT License
Copyright (c) Ivan Murzak

### Modifications Made:
- Fully integrated with NiDebugger for real-time theme switching.
- Modified theme management system to interface directly with NiDebugger's custom logging and inspection features.
- Namespace changed from `Unity.Theme` to `NiDebugger.Theme` to prevent conflicts with original library.

The original library is not usable without NiDebugger, and vice versa. Compatibility with the unmodified version is not guaranteed.

---

## Serialized Dictionaries (Inspector)
Repository: https://github.com/ErnSur/QuickEye-Utility
License: MIT License
Copyright (c) Ernest Suryś

### Modifications Made:
- Extracted and integrated only the serialized dictionary functionality from the original QuickEye-Utility library.
- Namespace changed from `QuickEye.Utility` to `NiDebugger.Internal.SerializableDictionary` to prevent conflicts with the original library.

This component has been adapted to work only in conjunction with NiDebugger and may not be compatible with the rest of the QuickEye-Utility library.

---

## License Information

All the above-mentioned libraries are licensed under the MIT License:

Permission is hereby granted, free of charge, to any person obtaining a copy of this software and associated documentation files (the "Software"), to deal in the Software without restriction, including without limitation the rights to use, copy, modify, merge, publish, distribute, sublicense, and/or sell copies of the Software, and to permit persons to whom the Software is furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.