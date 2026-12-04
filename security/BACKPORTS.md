# ImageSharp 2.1.13 security backport

Targets include .NET Standard 2.0 and .NET Framework 4.7.2 and 4.8.

Status: audit in progress; not a security-fixed release.

## Candidate advisories

Reviewed source at `1e5253b0d`. Git ancestry confirms upstream tag `v2.1.13`. The local consumer audit used package version `2.1.0-local.validation`, which affects NuGet range matching. The table includes the eleven consumer warnings and six additional candidates already tracked here. Ranges shown are the upstream intervals relevant to the 2.x comparison, or the lowest published interval where 2.x is excluded.

| Upstream advisory | Area | Published range | Fork assessment |
|---|---|---|---|
| [GHSA-29m3-m8cq-vcwf](https://github.com/SixLabors/ImageSharp/security/advisories/GHSA-29m3-m8cq-vcwf) | TIFF fax tile size | `>= 3.0.0, <= 3.2.0` | 2.1.13 falls outside the published ranges. |
| [GHSA-2cmq-823j-5qj8](https://github.com/SixLabors/ImageSharp/security/advisories/GHSA-2cmq-823j-5qj8) | Out-of-bounds Write in SixLabors ImageSharp | `< 2.1.10` | Upstream 2.1.13 baseline is above this affected range. |
| [GHSA-44ch-5xxf-8g8f](https://github.com/SixLabors/ImageSharp/security/advisories/GHSA-44ch-5xxf-8g8f) | PNG legacy profiles | `>= 2.0.0, <= 3.2.0` | In range. Review legacy profile parsing separately from compressed text limits. |
| [GHSA-5x7m-6737-26cr](https://github.com/SixLabors/ImageSharp/security/advisories/GHSA-5x7m-6737-26cr) | SixLabors.ImageSharp vulnerable to data leakage | `< 2.1.8` | Upstream 2.1.13 baseline is above this affected range. |
| [GHSA-63p8-c4ww-9cg7](https://github.com/SixLabors/ImageSharp/security/advisories/GHSA-63p8-c4ww-9cg7) | SixLabors ImageSharp Out-of-bounds Write | `< 2.1.9` | Upstream 2.1.13 baseline is above this affected range. |
| [GHSA-65x7-c272-7g7r](https://github.com/SixLabors/ImageSharp/security/advisories/GHSA-65x7-c272-7g7r) | Use After Free in SixLabors.ImageSharp | `< 2.1.7` | Upstream 2.1.13 baseline is above this affected range. |
| [GHSA-728h-j83x-rx28](https://github.com/SixLabors/ImageSharp/security/advisories/GHSA-728h-j83x-rx28) | BMP palette | `>= 1.0.0-beta0007, <= 3.2.0` | In range. BMP palette review pending. |
| [GHSA-g85r-6x2q-45w7](https://github.com/SixLabors/ImageSharp/security/advisories/GHSA-g85r-6x2q-45w7) | SixLabors.ImageSharp vulnerable to Memory Allocation with Excessive Size Value | `< 2.1.8` | Upstream 2.1.13 baseline is above this affected range. |
| [GHSA-gwg2-r3hj-4w44](https://github.com/SixLabors/ImageSharp/security/advisories/GHSA-gwg2-r3hj-4w44) | ImageSharp: ICC CLUT parsing allocates from unvalidated channel and grid dimensions | `>= 1.0.0-beta0001, < 3.2.0` | CLUT dimensions and payload checks in c3307ac60. Advisory-specific closure pending. |
| [GHSA-hh64-22wf-5398](https://github.com/SixLabors/ImageSharp/security/advisories/GHSA-hh64-22wf-5398) | TIFF JPEG strip recursion | `>= 2.0.0, <= 3.2.0` | In range. Verify nested decoder selection. |
| [GHSA-j3p4-wp97-rph4](https://github.com/SixLabors/ImageSharp/security/advisories/GHSA-j3p4-wp97-rph4) | ImageSharp: HistogramEqualization uses an unvalidated luminance as an unchecked histogram index | `>= 2.0.0, < 3.2.0` | Luminance index bounds in 5e1dcc50c. Advisory-specific closure pending. |
| [GHSA-j9gm-c75j-xc9q](https://github.com/SixLabors/ImageSharp/security/advisories/GHSA-j9gm-c75j-xc9q) | ImageSharp: TIFF CCITT T4 encoder can write past its compressed output buffer | `>= 2.0.0, < 3.2.0` | Encoder capacity checks in cd0d28a29 and regression tests in 49ab98f9c. Advisory-specific closure pending. |
| [GHSA-jjfr-hcj7-qf5w](https://github.com/SixLabors/ImageSharp/security/advisories/GHSA-jjfr-hcj7-qf5w) | ImageSharp: TIFF CCITT T6 encoder writes beyond an undersized output buffer | `>= 2.1.0, < 3.2.0` | Encoder capacity checks in cd0d28a29 and regression tests in 49ab98f9c. Advisory-specific closure pending. |
| [GHSA-qxrv-gp6x-rc23](https://github.com/SixLabors/ImageSharp/security/advisories/GHSA-qxrv-gp6x-rc23) | SixLabors ImageSharp has Excessive Memory Allocation in Gif Decoder | `< 2.1.9` | Upstream 2.1.13 baseline is above this affected range. |
| [GHSA-rqf5-2vx8-xhrm](https://github.com/SixLabors/ImageSharp/security/advisories/GHSA-rqf5-2vx8-xhrm) | EXR RLE and B44 | `>= 4.0.0, <= 4.1.3` | 4.x only. No EXR decoder in this source tree. |
| [GHSA-rxmq-m78w-7wmc](https://github.com/SixLabors/ImageSharp/security/advisories/GHSA-rxmq-m78w-7wmc) | SixLabors ImageSharp Has Infinite Loop in GIF Decoder When Skipping Malformed Comment Extension Blocks | `< 2.1.11` | Upstream 2.1.13 baseline is above this affected range. |
| [GHSA-wmxv-xphr-5c9g](https://github.com/SixLabors/ImageSharp/security/advisories/GHSA-wmxv-xphr-5c9g) | ImageSharp: BigTIFF IFD count can keep a decoder thread in a non-progressing loop | `>= 2.0.0, < 3.2.0` | ReadValues64 bounds the entry count by remaining bytes and uses a ulong index (9074db058). Advisory-specific closure pending. |

## Acceptance criteria

For each advisory record authoritative affected versions, baseline source path, upstream fix reference, licensing review, independently implemented fix or authorized backport, regression test and Windows net472 test results. Preserve public API and netstandard2.0. Do not copy differently licensed upstream code without permission. Do not suppress vulnerability warnings as a substitute for remediation.

Source: https://github.com/SixLabors/ImageSharp/security/advisories
