# CI/CD Configuration

This project uses GitHub Actions for continuous integration and continuous deployment.

## Workflows

### 1. **CI/CD Pipeline** (`.github/workflows/ci.yml`)
Runs automatically on push and pull request to `main` and `develop` branches.

**What it does:**
- Restores NuGet dependencies
- Builds the project in Release configuration
- Runs all unit/integration tests
- Uploads test results as artifacts
- Publishes test results to the PR/commit

**Triggers:**
- Push to `main` or `develop`
- Pull requests to `main` or `develop`

### 2. **Code Quality** (`.github/workflows/code-quality.yml`)
Analyzes code style and quality.

**What it does:**
- Enforces code style rules during build
- Performs static analysis

**Triggers:**
- Push to `main` or `develop`
- Pull requests to `main` or `develop`

### 3. **Deploy** (`.github/workflows/deploy.yml`)
Creates release builds and publishes artifacts.

**What it does:**
- Builds in Release configuration
- Publishes the application
- Uploads published files as artifacts
- (Optional) Deploys to Azure App Service or other platforms

**Triggers:**
- Push to `main` branch
- Successful completion of CI/CD Pipeline workflow

## Setup Instructions

### Initial Setup

1. **Push your code to GitHub**
   ```bash
   git init
   git add .
   git commit -m "Initial commit"
   git branch -M main
   git remote add origin https://github.com/yourusername/CSharp_Julio.git
   git push -u origin main
   ```

2. **Create main and develop branches** (if not exists)
   ```bash
   git checkout -b develop
   git push origin develop
   ```

### Optional: Deploy to Azure

If you want to deploy to Azure App Service:

1. Create an Azure App Service
2. Go to Deployment Center → GitHub Actions
3. Configure credentials and create `AZURE_PUBLISH_PROFILE` secret
4. Uncomment the deployment step in `.github/workflows/deploy.yml`

### Optional: Deploy to AWS

For AWS Elastic Beanstalk:
1. Add AWS credentials as repository secrets
2. Update the deploy workflow accordingly

## Viewing Results

### GitHub Actions Dashboard
1. Go to your repository on GitHub
2. Click **Actions** tab
3. Monitor workflows and view logs

### Test Reports
- Test results are automatically published to PRs
- Artifacts are available for download in each workflow run

### Build Artifacts
- Published builds are available in the **Deploy** workflow artifacts

## Repository Secrets

Add these in GitHub → Settings → Secrets and variables → Actions

```
AZURE_PUBLISH_PROFILE    # For Azure deployment
AWS_ACCESS_KEY_ID        # For AWS deployment
AWS_SECRET_ACCESS_KEY    # For AWS deployment
```

## Troubleshooting

### Workflow fails on dependencies
```bash
# Clean and restore locally first
dotnet clean
dotnet restore
dotnet build
```

### Tests pass locally but fail in CI
- Check .NET version compatibility
- Ensure all test dependencies are in the .csproj file
- Review CI logs for specific errors

### Deployment issues
- Verify environment secrets are set correctly
- Check Azure/AWS credentials and permissions
- Review deployment logs in GitHub Actions

## Modifying Workflows

Edit files in `.github/workflows/` to customize:
- Build configurations
- Test settings
- Deployment targets
- Notification channels

Changes take effect immediately on next push.
