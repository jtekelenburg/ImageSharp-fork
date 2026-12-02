# ImageSharp 2.1.13 security backport

Target: .NET Standard 2.0 / .NET Framework 4.7.2.

Status: audit in progress; not a security-fixed release.

## Candidate advisories

All entries require verification against official affected-version ranges and baseline code. No entries are marked fixed.

| Advisory | Candidate area | Status |
|---|---|---|
| GHSA-728h-j83x-rx28 | BMP allocation | Pending |
| GHSA-hh64-22wf-5398 | TIFF recursion | Pending |
| GHSA-29m3-m8cq-vcwf | TIFF bounds | Pending |
| GHSA-44ch-5xxf-8g8f | PNG metadata | Pending |
| GHSA-j3p4-wp97-rph4 | Histogram processing | Pending |
| GHSA-jjfr-hcj7-qf5w | TIFF T6 | Pending |
| GHSA-j9gm-c75j-xc9q | TIFF T4 | Pending |
| GHSA-gwg2-r3hj-4w44 | ICC metadata | Pending |
| GHSA-wmxv-xphr-5c9g | BigTIFF applicability | Pending |
| GHSA-rqf5-2vx8-xhrm | EXR applicability | Pending |

## Acceptance criteria

For each advisory record authoritative affected versions, baseline source path, upstream fix reference, licensing review, independently implemented fix or authorized backport, regression test and Windows net472 test results. Preserve public API and netstandard2.0. Do not copy differently licensed upstream code without permission. Do not suppress vulnerability warnings as a substitute for remediation.

Source: https://github.com/SixLabors/ImageSharp/security/advisories
