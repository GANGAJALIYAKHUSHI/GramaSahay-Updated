
<%@ Page Title="Scheme Details" Language="C#" MasterPageFile="~/User.Master" AutoEventWireup="true" CodeBehind="SchemeDetails.aspx.cs" Inherits="Gramsahay.SchemeDetails" ResponseEncoding="utf-8" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .back-schemes-link {
            display: inline-flex;
            align-items: center;
            gap: 6px;
            font-size: 13px;
            font-weight: 600;
            color: #2563eb;
            text-decoration: none;
            margin-bottom: 22px;
        }

        .back-schemes-link:hover {
            text-decoration: underline;
        }

        .scheme-detail-grid {
            display: grid;
            grid-template-columns: 1.8fr 1fr;
            gap: 28px;
            align-items: start;
        }

        .detail-left-wrap {
            display: flex;
            flex-direction: column;
            gap: 22px;
        }

        .detail-box-card {
            background: #ffffff;
            border: 1px solid #e2e8f0;
            border-radius: 12px;
            padding: 28px;
            box-shadow: 0 2px 8px rgba(0, 0, 0, 0.02);
        }

        .detail-header-top {
            display: flex;
            align-items: center;
            justify-content: space-between;
            margin-bottom: 12px;
        }

        .category-pill {
            font-size: 12px;
            font-weight: 700;
            padding: 4px 12px;
            border-radius: 6px;
            background-color: #dcfce7;
            color: #15803d;
        }

        .btn-save-scheme {
            background: #ffffff;
            border: 1px solid #e2e8f0;
            border-radius: 6px;
            padding: 6px 14px;
            font-size: 12.5px;
            font-weight: 600;
            color: #475569;
            display: flex;
            align-items: center;
            gap: 6px;
            cursor: pointer;
            transition: all 0.15s;
        }

        .btn-save-scheme:hover {
            border-color: #cbd5e1;
            background: #f8fafc;
        }

        .detail-scheme-title {
            font-size: 22px;
            font-weight: 800;
            color: #0f172a;
            margin-bottom: 6px;
        }

        .detail-ministry-row {
            display: flex;
            align-items: center;
            gap: 8px;
            font-size: 13px;
            color: #64748b;
            margin-bottom: 16px;
        }

        .detail-desc-text {
            font-size: 14px;
            color: #475569;
            line-height: 1.6;
        }

        .section-header-row {
            display: flex;
            align-items: center;
            gap: 10px;
            font-size: 15px;
            font-weight: 700;
            color: #0f172a;
            margin-bottom: 20px;
        }

        .criteria-icon {
            color: #10b981;
        }

        .criteria-metrics-3col {
            display: grid;
            grid-template-columns: repeat(3, 1fr);
            gap: 16px;
            margin-bottom: 16px;
        }

        .metric-cell {
            background-color: #f8fafc;
            border: 1px solid #f1f5f9;
            border-radius: 8px;
            padding: 14px 16px;
            display: flex;
            flex-direction: column;
            gap: 4px;
        }

        .metric-cell-label {
            font-size: 11.5px;
            color: #64748b;
            font-weight: 500;
        }

        .metric-cell-val {
            font-size: 14px;
            font-weight: 700;
            color: #0f172a;
        }

        .occupation-cell {
            background-color: #f8fafc;
            border: 1px solid #f1f5f9;
            border-radius: 8px;
            padding: 14px 16px;
            display: flex;
            flex-direction: column;
            gap: 4px;
        }

        .doc-items-list {
            list-style: none;
            display: flex;
            flex-direction: column;
            gap: 12px;
        }

        .doc-item-row {
            display: flex;
            align-items: center;
            gap: 10px;
            font-size: 13.5px;
            color: #334155;
            font-weight: 500;
        }

        .doc-chevron {
            color: #10b981;
            font-size: 14px;
            font-weight: 700;
        }

        .detail-right-wrap {
            display: flex;
            flex-direction: column;
            gap: 20px;
        }

        .benefit-dark-card {
            background-color: #0e1e36;
            color: #ffffff;
            border-radius: 12px;
            padding: 24px;
            box-shadow: 0 4px 14px rgba(14, 30, 54, 0.15);
        }

        .benefit-card-tag {
            font-size: 11px;
            font-weight: 700;
            letter-spacing: 0.08em;
            text-transform: uppercase;
            color: #94a3b8;
            margin-bottom: 8px;
        }

        .benefit-amount-text {
            font-size: 24px;
            font-weight: 800;
            color: #ffffff;
        }

        .apply-white-card {
            background: #ffffff;
            border: 1px solid #e2e8f0;
            border-radius: 12px;
            padding: 24px;
            box-shadow: 0 2px 8px rgba(0, 0, 0, 0.02);
        }

        .apply-card-title {
            font-size: 15px;
            font-weight: 700;
            color: #0f172a;
            margin-bottom: 6px;
        }

        .apply-card-sub {
            font-size: 12.5px;
            color: #64748b;
            line-height: 1.5;
            margin-bottom: 20px;
        }

        .btn-apply-online {
            display: flex;
            width: 100%;
            height: 44px;
            background-color: #0e1e36;
            color: #ffffff !important;
            border: none;
            border-radius: 8px;
            font-size: 13.5px;
            font-weight: 700;
            cursor: pointer;
            transition: background 0.15s;
            text-decoration: none;
            align-items: center;
            justify-content: center;
        }

        .btn-apply-online:hover {
            background-color: #172a4d;
        }

        @media (max-width: 900px) {
            .scheme-detail-grid {
                grid-template-columns: 1fr;
            }

            .criteria-metrics-3col {
                grid-template-columns: 1fr;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <a href="EligibleSchemes.aspx" class="back-schemes-link">
        &larr; Back to Schemes
    </a>

    <div class="scheme-detail-grid">

        <!-- LEFT COLUMN -->
        <div class="detail-left-wrap">

            <!-- SCHEME HEADER -->
            <div class="detail-box-card">

                <div class="detail-header-top">

                    <span id="badgeCategory" runat="server" class="category-pill">
                        Agriculture
                    </span>

                    <button type="button"
                        class="btn-save-scheme"
                        onclick="this.innerHTML = this.innerHTML.indexOf('Saved') > -1 ? 'Save' : 'Saved';">

                        <svg width="14" height="14" viewBox="0 0 24 24"
                            fill="none" stroke="currentColor"
                            stroke-width="2">
                            <path d="m19 21-7-4-7 4V5a2 2 0 0 1 2-2h10a2 2 0 0 1 2 2v16z"></path>
                        </svg>

                        Save
                    </button>

                </div>

                <h1 class="detail-scheme-title">
                    <asp:Literal ID="litSchemeName" runat="server"
                        Text="PM Kisan Samman Nidhi"></asp:Literal>
                </h1>

                <div class="detail-ministry-row">

                    <svg width="15" height="15" viewBox="0 0 24 24"
                        fill="none" stroke="currentColor"
                        stroke-width="2">
                        <path d="M3 21h18"></path>
                        <path d="M3 10h18"></path>
                        <path d="M5 6l7-3 7 3"></path>
                        <path d="M4 10v11"></path>
                        <path d="M20 10v11"></path>
                    </svg>

                    <span>
                        <asp:Literal ID="litMinistry" runat="server"
                            Text="Ministry of Agriculture"></asp:Literal>
                    </span>

                </div>

                <p class="detail-desc-text">
                    <asp:Literal ID="litDescription" runat="server"
                        Text="Provides income support of &#8377;6,000 per year to all landholding farmer families across the country in three equal installments of &#8377;2,000 each directly to bank accounts."></asp:Literal>
                </p>

            </div>

            <!-- ELIGIBILITY CRITERIA -->
            <div class="detail-box-card">

                <div class="section-header-row">

                    <svg class="criteria-icon" width="18" height="18"
                        viewBox="0 0 24 24" fill="none"
                        stroke="currentColor" stroke-width="2">
                        <circle cx="12" cy="12" r="10"></circle>
                        <polyline points="12 6 12 12 16 14"></polyline>
                    </svg>

                    <span>Eligibility Criteria</span>

                </div>

                <div class="criteria-metrics-3col">

                    <div class="metric-cell">
                        <span class="metric-cell-label">Min Age</span>
                        <span class="metric-cell-val">
                            <asp:Literal ID="litMinAge" runat="server"
                                Text="18 years"></asp:Literal>
                        </span>
                    </div>

                    <div class="metric-cell">
                        <span class="metric-cell-label">Max Age</span>
                        <span class="metric-cell-val">
                            <asp:Literal ID="litMaxAge" runat="server"
                                Text="65 years"></asp:Literal>
                        </span>
                    </div>

                    <div class="metric-cell">
                        <span class="metric-cell-label">Max Income</span>
                        <span class="metric-cell-val">
                            <asp:Literal ID="litMaxIncome" runat="server"
                                Text="&#8377;200,000"></asp:Literal>
                        </span>
                    </div>

                </div>

                <div class="occupation-cell">

                    <span class="metric-cell-label">
                        Eligible Occupations
                    </span>

                    <span class="metric-cell-val">
                        <asp:Literal ID="litOccupations" runat="server"
                            Text="Farmer"></asp:Literal>
                    </span>

                </div>

            </div>

            <!-- REQUIRED DOCUMENTS -->
            <div class="detail-box-card">

                <div class="section-header-row">

                    <svg width="18" height="18" viewBox="0 0 24 24"
                        fill="none" stroke="currentColor"
                        stroke-width="2">
                        <path d="M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z"></path>
                        <polyline points="14 2 14 8 20 8"></polyline>
                    </svg>

                    <span>Required Documents</span>

                </div>

                <ul class="doc-items-list">
                    <li class="doc-item-row">
                        <span class="doc-chevron">&rsaquo;</span>
                        <span>Aadhaar Card</span>
                    </li>

                    <li class="doc-item-row">
                        <span class="doc-chevron">&rsaquo;</span>
                        <span>Land ownership documents</span>
                    </li>

                    <li class="doc-item-row">
                        <span class="doc-chevron">&rsaquo;</span>
                        <span>Bank passbook</span>
                    </li>

                    <li class="doc-item-row">
                        <span class="doc-chevron">&rsaquo;</span>
                        <span>Passport-size photograph</span>
                    </li>
                </ul>

            </div>

        </div>

        <!-- RIGHT COLUMN -->
        <div class="detail-right-wrap">

            <div class="benefit-dark-card">

                <div class="benefit-card-tag">
                    SCHEME BENEFIT
                </div>

                <div class="benefit-amount-text">
                    <asp:Literal ID="litBenefit" runat="server"
                        Text="&#8377;6,000 per year"></asp:Literal>
                </div>

            </div>

            <div class="apply-white-card">

                <h3 class="apply-card-title">
                    Apply for This Scheme
                </h3>

                <p class="apply-card-sub">
                    Ensure you have all required documents ready before applying.
                    You will be redirected to the official government portal.
                </p>

                <asp:HyperLink ID="hlApplyOnline" runat="server"
                    Text="Apply Online ↗"
                    CssClass="btn-apply-online"
                    Target="_blank"
                    rel="noopener noreferrer" />

            </div>

        </div>

    </div>

</asp:Content>
