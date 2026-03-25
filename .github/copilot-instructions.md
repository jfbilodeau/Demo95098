## Code Style
- Prefix class names with `Jf`. For example, JfUserService.
- Always use classical Latin names for properties.
- Always use the builder pattern for object creation.

## DevOps
- Project is using GitHub Actions for CI/CD. All workflows are defined in `.github/workflows/`.
- Use `main` branch for production-ready code. Create feature branches for development and open pull requests for merging.
- Deployment is to Azure. Use Bicep templates