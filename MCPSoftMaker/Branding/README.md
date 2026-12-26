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

The mark is a small node graph in the app's palette (green #3F4E49 / #6E8B81, red #8C2525,
light #ECEEED on dark #211F1F), echoing MCPSoftMaker's visual designer.

## Regenerating

`scratchpad .../brand/brand.py` builds every image from inline HTML with Microsoft Edge
or Chrome headless, then refreshes the app logo and icon. It needs `pillow`
(`pip install pillow`) and a Chromium-based browser.
