$ErrorActionPreference = 'Stop'
$type = Add-Type -PassThru -Path (Join-Path $PSScriptRoot '../1.7/Source/QuestLimits.cs')
$flags = [Reflection.BindingFlags]'NonPublic, Static'
$population = $type.GetMethod('PopulationCap', $flags)
$wealth = $type.GetMethod('WealthCap', $flags)

function Assert-Equal($actual, $expected) {
    if ($actual -ne $expected) { throw "Expected $expected, got $actual" }
}

Assert-Equal ($population.Invoke($null, [object[]]@(19, 25, 5))) 4
Assert-Equal ($population.Invoke($null, [object[]]@(40, 25, 5))) 5
Assert-Equal ($population.Invoke($null, [object[]]@(2, 25, 5))) 0
Assert-Equal ($wealth.Invoke($null, [object[]]@([single]20000, 5, 5000))) 1000
Assert-Equal ($wealth.Invoke($null, [object[]]@([single]200000, 5, 5000))) 5000
Assert-Equal ($wealth.Invoke($null, [object[]]@([single]0, 5, 5000))) 0
'Quest limit math: 6 checks passed.'
