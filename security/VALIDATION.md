# Full security validation scope

Audit every supported decoder, encoder, metadata parser, decompression path, allocator and processing operation. Include BMP, PNG, JPEG, GIF, TIFF, WebP, TGA, PBM and other formats present in the baseline. Verify format presence rather than assuming support.

For each candidate advisory: verify official affected ranges, inspect baseline call paths, document applicability, implement licensed or independent remediation, add malformed-input regression tests and valid-image compatibility tests.

Release gates: netstandard2.0 compilation, actual Windows net472 execution, API compatibility, bounded resource consumption, regression suite, dependency audit, package provenance and Rock integration tests. No advisory is considered fixed until verified. No release is authorized by this document.
