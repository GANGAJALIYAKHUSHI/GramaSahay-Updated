
<%@ Page Title="Eligible Schemes" Language="C#" MasterPageFile="~/User.Master" AutoEventWireup="true" CodeBehind="EligibleSchemes.aspx.cs" Inherits="Gramsahay.EligibleSchemes" ResponseEncoding="utf-8" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        /* ELIGIBLE SCHEMES SPECIFIC STYLES */
        .schemes-header-row {
            margin-bottom: 24px;
        }

        .schemes-page-title {
            font-size: 22px;
            font-weight: 800;
            color: #0f172a;
        }

        .schemes-page-sub {
            font-size: 13.5px;
            color: #64748b;
            margin-top: 2px;
        }

        /* SEARCH & FILTER BAR */
        .schemes-search-bar {
            display: flex;
            align-items: center;
            gap: 16px;
            background: #ffffff;
            border: 1px solid #e2e8f0;
            border-radius: 12px;
            padding: 10px 16px;
            margin-bottom: 28px;
            box-shadow: 0 2px 8px rgba(0, 0, 0, 0.02);
        }

        .search-input-wrap {
            display: flex;
            align-items: center;
            gap: 10px;
            flex: 1;
        }

        .search-input-wrap svg {
            color: #94a3b8;
            flex-shrink: 0;
        }

        .search-field {
            width: 100%;
            border: none;
            outline: none;
            font-size: 14px;
            color: #0f172a;
            background: transparent;
        }

        .category-select {
            border: 1px solid #e2e8f0;
            border-radius: 8px;
            padding: 8px 14px;
            font-size: 13.5px;
            color: #334155;
            outline: none;
            background: #ffffff;
            cursor: pointer;
            font-weight: 500;
        }

        /* SCHEMES GRID */
        .schemes-cards-grid {
            display: grid;
            grid-template-columns: repeat(3, 1fr);
            gap: 24px;
        }

        .scheme-card {
            background: #ffffff;
            border: 1px solid #e2e8f0;
            border-radius: 12px;
            padding: 24px 22px;
            display: flex;
            flex-direction: column;
            justify-content: space-between;
            box-shadow: 0 2px 8px rgba(0, 0, 0, 0.02);
            transition: all 0.2s ease;
        }

        .scheme-card:hover {
            transform: translateY(-2px);
            border-color: #cbd5e1;
            box-shadow: 0 8px 20px rgba(0, 0, 0, 0.04);
        }

        .scheme-card-top {
            display: flex;
            align-items: center;
            justify-content: space-between;
            margin-bottom: 14px;
        }

        .scheme-category-badge {
            font-size: 11.5px;
            font-weight: 700;
            padding: 4px 10px;
            border-radius: 6px;
        }

        .badge-agri { background-color: #dcfce7; color: #15803d; }
        .badge-housing { background-color: #ccfbf1; color: #0f766e; }
        .badge-health { background-color: #dbeafe; color: #1d4ed8; }
        .badge-energy { background-color: #e0f2fe; color: #0369a1; }
        .badge-edu { background-color: #e0e7ff; color: #4338ca; }
        .badge-emp { background-color: #ede9fe; color: #6d28d9; }

        .scheme-bookmark-btn {
            background: none;
            border: none;
            cursor: pointer;
            color: #cbd5e1;
            display: flex;
            align-items: center;
            padding: 4px;
            transition: color 0.15s;
        }

        .scheme-bookmark-btn.saved {
            color: #f59e0b;
        }

        .scheme-bookmark-btn:hover {
            color: #f59e0b;
        }

        .scheme-title {
            font-size: 15.5px;
            font-weight: 700;
            color: #0f172a;
            margin-bottom: 4px;
            line-height: 1.35;
        }

        .scheme-ministry {
            font-size: 12px;
            color: #64748b;
            margin-bottom: 12px;
        }

        .scheme-desc {
            font-size: 13px;
            color: #475569;
            line-height: 1.5;
            margin-bottom: 16px;
            display: -webkit-box;
            -webkit-line-clamp: 3;
            -webkit-box-orient: vertical;
            overflow: hidden;
        }

        .scheme-benefit-highlight {
            font-size: 13px;
            font-weight: 700;
            color: #10b981;
            display: flex;
            align-items: center;
            gap: 6px;
            margin-bottom: 20px;
        }

        .scheme-benefit-highlight svg {
            flex-shrink: 0;
        }

        .scheme-card-actions {
            display: grid;
            grid-template-columns: 1fr 1fr;
            gap: 10px;
            margin-top: auto;
        }

        .btn-view-details {
            background-color: #ffffff;
            color: #334155;
            border: 1px solid #cbd5e1;
            padding: 9px 0;
            border-radius: 8px;
            font-size: 12.5px;
            font-weight: 600;
            text-align: center;
            text-decoration: none;
            display: flex;
            align-items: center;
            justify-content: center;
            gap: 6px;
            transition: all 0.15s;
        }

        .btn-view-details:hover {
            background-color: #f8fafc;
            border-color: #94a3b8;
            color: #0f172a;
        }

        /* APPLY NOW BUTTON */
        .btn-apply-now {
            background-color: #10b981;
            color: #ffffff;
            border: none;
            padding: 9px 0;
            border-radius: 8px;
            font-size: 12.5px;
            font-weight: 700;
            text-align: center;
            text-decoration: none;
            display: flex;
            align-items: center;
            justify-content: center;
            transition: background 0.15s;
            cursor: pointer;
        }

        .btn-apply-now:hover {
            background-color: #059669;
            color: #ffffff;
        }

        @media (max-width: 1024px) {
            .schemes-cards-grid {
                grid-template-columns: repeat(2, 1fr);
            }
        }

        @media (max-width: 640px) {
            .schemes-cards-grid {
                grid-template-columns: 1fr;
            }

            .schemes-search-bar {
                flex-direction: column;
                align-items: stretch;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <!-- PAGE HEADER -->
    <div class="schemes-header-row">
        <h1 class="schemes-page-title">Eligible Schemes</h1>
        <p class="schemes-page-sub">Matching your profile</p>
    </div>

    <!-- SEARCH AND FILTER -->
    <div class="schemes-search-bar">

        <div class="search-input-wrap">
            <svg width="18" height="18" viewBox="0 0 24 24"
                 fill="none" stroke="currentColor" stroke-width="2"
                 stroke-linecap="round" stroke-linejoin="round">
                <circle cx="11" cy="11" r="8"></circle>
                <line x1="21" y1="21" x2="16.65" y2="16.65"></line>
            </svg>

            <asp:TextBox ID="txtSearch"
                runat="server"
                CssClass="search-field"
                placeholder="Search schemes by name or ministry..."
                AutoPostBack="true"
                OnTextChanged="txtSearch_TextChanged">
            </asp:TextBox>
        </div>

        <asp:DropDownList ID="ddlCategory"
            runat="server"
            CssClass="category-select"
            AutoPostBack="true"
            OnSelectedIndexChanged="ddlCategory_SelectedIndexChanged">

            <asp:ListItem Value="All" Selected="True">All Categories</asp:ListItem>
            <asp:ListItem Value="Agriculture">Agriculture</asp:ListItem>
            <asp:ListItem Value="Housing">Housing</asp:ListItem>
            <asp:ListItem Value="Health">Health</asp:ListItem>
            <asp:ListItem Value="Energy">Energy</asp:ListItem>
            <asp:ListItem Value="Education">Education</asp:ListItem>
            <asp:ListItem Value="Employment">Employment</asp:ListItem>

        </asp:DropDownList>
    </div>

    <!-- SCHEMES CARDS -->
    <div class="schemes-cards-grid">

        <asp:Repeater ID="rptSchemes" runat="server">

            <ItemTemplate>

                <div class="scheme-card">

                    <div>

                        <!-- CATEGORY AND BOOKMARK -->
                        <div class="scheme-card-top">

                            <span class='scheme-category-badge <%# Eval("CategoryCssClass") %>'>
                                <%# Eval("Category") %>
                            </span>

                            <asp:LinkButton ID="btnToggleBookmark"
                                runat="server"
                                CssClass='<%# Convert.ToBoolean(Eval("IsSaved")) ? "scheme-bookmark-btn saved" : "scheme-bookmark-btn" %>'
                                OnClick="btnToggleBookmark_Click"
                                CommandArgument='<%# Eval("Id") %>'>

                                <svg width="18" height="18"
                                     viewBox="0 0 24 24"
                                     fill='<%# Convert.ToBoolean(Eval("IsSaved")) ? "currentColor" : "none" %>'
                                     stroke="currentColor"
                                     stroke-width="2"
                                     stroke-linecap="round"
                                     stroke-linejoin="round">

                                    <path d="m19 21-7-4-7 4V5a2 2 0 0 1 2-2h10a2 2 0 0 1 2 2v16z"></path>

                                </svg>

                            </asp:LinkButton>

                        </div>

                        <!-- SCHEME INFORMATION -->
                        <h3 class="scheme-title">
                            <%# Eval("Name") %>
                        </h3>

                        <div class="scheme-ministry">
                            <%# Eval("Ministry") %>
                        </div>

                        <p class="scheme-desc">
                            <%# Eval("Description") %>
                        </p>

                        <!-- BENEFIT -->
                        <div class="scheme-benefit-highlight">

                            <svg width="15" height="15"
                                 viewBox="0 0 24 24"
                                 fill="#10b981"
                                 stroke="#10b981">

                                <polygon points="12 2 15.09 8.26 22 9.27 17 14.14 18.18 21.02 12 17.77 5.82 21.02 7 14.14 2 9.27 8.91 8.26 12 2"></polygon>

                            </svg>

                            <span>
                                <%# Eval("Benefit") %>
                            </span>

                        </div>

                    </div>

                    <!-- CARD BUTTONS -->
                    <div class="scheme-card-actions">

                        <!-- VIEW DETAILS -->
                        <a href='SchemeDetails.aspx?id=<%# Eval("Id") %>'
                           class="btn-view-details">

                            <svg width="14" height="14"
                                 viewBox="0 0 24 24"
                                 fill="none"
                                 stroke="currentColor"
                                 stroke-width="2"
                                 stroke-linecap="round"
                                 stroke-linejoin="round">

                                <circle cx="12" cy="12" r="10"></circle>
                                <polyline points="12 6 12 12 16 14"></polyline>

                            </svg>

                            View Details

                        </a>

                        <!-- APPLY NOW: OPEN OFFICIAL WEBSITE -->
                        <a href='<%# Eval("ApplyUrl") %>'
                           target="_blank"
                           rel="noopener noreferrer"
                           class="btn-apply-now">

                            Apply Now ↗

                        </a>

                    </div>

                </div>

            </ItemTemplate>

        </asp:Repeater>

    </div>

</asp:Content>
