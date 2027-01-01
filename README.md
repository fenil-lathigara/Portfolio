# Fenil Lathigara — Portfolio

Personal portfolio built with ASP.NET Core MVC on .NET 10. It is a self-contained site: no database, contact form, API key, or background worker.

## Run locally

```bash
cd Portfolio
dotnet run
```

The HTTPS profile is in `Portfolio/Properties/launchSettings.json`.

## Photo and resume

The portrait and resume link are rendered only when the files exist.

- Photo: `Portfolio/wwwroot/images/fenil-lathigara.jpg`  
  `.jpeg`, `.png`, and `.webp` with the same file name are also accepted. `.jpg` is preferred.
- Resume: `Portfolio/wwwroot/files/Fenil-Lathigara-Resume.pdf`

Add the file, then restart locally or redeploy. Do not commit a substitute photo.

## Deploy on Vercel

The repository-root `Dockerfile` is a multi-stage .NET 10 build. The app listens on `0.0.0.0` and the `PORT` environment variable (the image defaults `PORT` to `80`).

1. Push this repository to Git.
2. In Vercel, import the repository as a new project.
3. Set **Framework Preset** to **Container** if it is not detected from the root `Dockerfile`. Leave **Root Directory** as the repository root, not the inner `Portfolio` folder.
4. Leave Install Command, Build Command, and Output Directory empty. Vercel builds the Dockerfile.
5. No environment variables are required. If the deployment log reports a permission error binding port 80, set `PORT` to `8080` for Production and Preview, then redeploy. Vercel routes to that port, and the app binds to it.
6. Open the deployment URL and confirm the page, section links, and contact links.

Container Runtime runs the site as a Vercel Function on Fluid compute. It is available on the Hobby plan. The container has no persistent disk and scales down when idle, which is why this site does not store uploads or run a background job.
