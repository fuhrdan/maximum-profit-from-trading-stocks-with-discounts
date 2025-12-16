//*****************************************************************************
//** 3562. Maximum Profit from Trading Stocks with Discounts        leetcode **
//*****************************************************************************
//** Today’s cost weighs gain and pain,                                      **
//** Tomorrow’s sale may tip the scale.                                      **
//** Spend with care, let discounts grow,                                    **
//** Max profit climbs from root below.                                      **
//*****************************************************************************

#define MAXN 160
#define MAXB 160

static int tree[MAXN][MAXN];
static int treeSize[MAXN];

static int dp0[MAXN][MAXB + 1];
static int dp1[MAXN][MAXB + 1];

static int presentG[MAXN];
static int futureG[MAXN];
static int budgetG;

static int max(int a, int b)
{
    return a > b ? a : b;
}

static void mergeDP(int* A, int* B, int* out)
{
    int i, j;

    for (i = 0; i <= budgetG; i++)
    {
        out[i] = INT_MIN / 2;
    }

    for (i = 0; i <= budgetG; i++)
    {
        if (A[i] <= INT_MIN / 4) continue;

        for (j = 0; j + i <= budgetG; j++)
        {
            if (B[j] <= INT_MIN / 4) continue;

            out[i + j] = max(out[i + j], A[i] + B[j]);
        }
    }
}

static void dfs(int u)
{
    int i, b;

    int noDisc[MAXB + 1];
    int withDisc[MAXB + 1];
    int tmp[MAXB + 1];

    for (b = 0; b <= budgetG; b++)
    {
        noDisc[b] = 0;
        withDisc[b] = 0;
    }

    for (i = 0; i < treeSize[u]; i++)
    {
        int v = tree[u][i];
        dfs(v);

        mergeDP(noDisc, dp0[v], tmp);
        memcpy(noDisc, tmp, sizeof(int) * (budgetG + 1));

        mergeDP(withDisc, dp1[v], tmp);
        memcpy(withDisc, tmp, sizeof(int) * (budgetG + 1));
    }

    for (b = 0; b <= budgetG; b++)
    {
        dp0[u][b] = noDisc[b];
        dp1[u][b] = noDisc[b];
    }

    {
        int cost = presentG[u];
        int profit = futureG[u] - cost;

        for (b = cost; b <= budgetG; b++)
        {
            dp0[u][b] = max(dp0[u][b], withDisc[b - cost] + profit);
        }
    }

    {
        int cost = presentG[u] / 2;
        int profit = futureG[u] - cost;

        for (b = cost; b <= budgetG; b++)
        {
            dp1[u][b] = max(dp1[u][b], withDisc[b - cost] + profit);
        }
    }
}
int maxProfit(int n, int* present, int presentSize, int* future, int futureSize, int** hierarchy, int hierarchySize, int* hierarchyColSize, int budget) {
    int i, b;
    int result = 0;

    budgetG = budget;

    for (i = 0; i < n; i++)
    {
        treeSize[i] = 0;
        presentG[i] = present[i];
        futureG[i] = future[i];
    }

    for (i = 0; i < hierarchySize; i++)
    {
        int u = hierarchy[i][0] - 1;
        int v = hierarchy[i][1] - 1;
        tree[u][treeSize[u]++] = v;
    }

    dfs(0);

    for (b = 0; b <= budgetG; b++)
    {
        result = max(result, dp0[0][b]);
    }

    return result;
}