# MCPSoftMaker brand images

Ready-to-use images for the GitHub repository and for LinkedIn. They carry only the
product name and its tagline — no personal details.

| File | Size | Use |
|------|------|-----|
| `logo-1024.png` | 1024×1024 | The app mark. Also saved as `src/MCPSoftMaker/softmaker.png` and `src/MCPSoftMaker/Assets/softmaker.ico`. |
| `github-avatar-1000x1000.png` | 1000×1000 | GitHub profile or organization **avatar** (square). |
| `github-social-1280x640.png` | 1280×640 | GitHub **Settings → Social preview**. |
| `linkedin-banner-1584x396.png` | 1584×396 | LinkedIn profile or company **cover image**. |
| `linkedin-post-1200x1500.png` | 1200×1500 | A LinkedIn **post** (portrait). |

The mark is the **SM** monogram on a maroon rounded square (red #8C2525, white letters),
set on MCPSoftMaker's light grid background (#2B3532 text, #9DAFA8 chip borders), echoing
the product's visual designer. Every image shares the same tagline — *"Draw a program with
a visual screen. Claude Code writes its source code."* — and the language chips
**C# · C++ · Python · TypeScript · JavaScript · Java · Rust**.

## Previews

### Logo
![MCPSoftMaker logo](logo-1024.png)

### GitHub avatar
![GitHub avatar](github-avatar-1000x1000.png)

### GitHub social preview
![GitHub social preview](github-social-1280x640.png)

### LinkedIn cover
![LinkedIn cover](linkedin-banner-1584x396.png)

### LinkedIn post
![LinkedIn post](linkedin-post-1200x1500.png)

## Regenerating

`scratchpad .../brand/compose.py` rebuilds the logo, the GitHub social preview and the
LinkedIn post from the shared palette, reusing the window mock-up cropped from the
LinkedIn cover so every image stays in the same style. It needs `pillow` and `numpy`
(`pip install pillow numpy`).
