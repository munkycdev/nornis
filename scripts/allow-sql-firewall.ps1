<#
.SYNOPSIS
Lets a deploy identity manage the firewall rules of the shared SQL server, and nothing else on it. Safe to run again.

.DESCRIPTION
The deploy applies migrations from a GitHub machine, which the firewall doesn't let in. with-sql-firewall.sh adds a
rule for that one address while they run, and needs this right to do it. The server takes only Entra sign-ins, so
getting past the firewall is not enough to get in. The same file is in Nornis, Athenor and Miseva; whichever runs
first creates the role.

Prereqs: az signed in as someone who may create roles in the subscription.

.EXAMPLE
./scripts/allow-sql-firewall.ps1 -ClientId <the deploy identity's application id>
#>
#Requires -Version 7.3
[CmdletBinding(PositionalBinding = $false)]
param(
    [Parameter(Mandatory)] [guid] $ClientId,
    [string] $ResourceGroup = 'rg-chronicis-dev',
    [string] $SqlServer = 'sql-chronicis-dev',
    [string] $Role = 'SQL firewall rules'
)

$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true

$groupId = az group show -n $ResourceGroup --query id -o tsv
$serverId = az sql server show -g $ResourceGroup -n $SqlServer --query id -o tsv
$principal = az ad sp show --id $ClientId --query id -o tsv

if (-not (az role definition list --name $Role --scope $groupId --query '[0].name' -o tsv)) {
    $file = New-TemporaryFile
    try {
        [ordered]@{
            Name             = $Role
            Description      = 'Add, list and remove firewall rules on a SQL server.'
            Actions          = @(
                'Microsoft.Sql/servers/firewallRules/read'
                'Microsoft.Sql/servers/firewallRules/write'
                'Microsoft.Sql/servers/firewallRules/delete'
            )
            AssignableScopes = @($groupId)
        } | ConvertTo-Json | Set-Content $file
        az role definition create --role-definition "@$file" -o none
    }
    finally { Remove-Item $file }
    Write-Host "  created the role '$Role'"
    # Azure takes a moment before a new role can be assigned.
    Start-Sleep -Seconds 30
}

az role assignment create --assignee-object-id $principal --assignee-principal-type ServicePrincipal `
    --role $Role --scope $serverId -o none
Write-Host "  $ClientId may manage the firewall rules of $SqlServer"
