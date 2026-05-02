// --------------------------------------------------------------------------------------------------
// PIXELSHADERS:
// --------------------------------------------------------------------------------------------------
sampler TextureSampler : register(s0);


float4 Negative(float4 color : COLOR0, float2 texCoord : TEXCOORD0) : COLOR0
{
	float4 tex = tex2D(TextureSampler, texCoord);  
    return float4((float3(1,1,1)-tex.xyz),tex.w);
}

// --------------------------------------------------------------------------------------------------
// TECHNIQUES:
// --------------------------------------------------------------------------------------------------

technique NegativeFX
{
    pass P0
    {
        PixelShader  = compile ps_2_0 Negative();
    }
}


