using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Fartak.Infrastructure.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "app_settings",
                columns: table => new
                {
                    key = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    value = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_app_settings", x => x.key);
                });

            migrationBuilder.CreateTable(
                name: "case_statuses",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    code = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    title = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    group_code = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    sort_order = table.Column<short>(type: "smallint", nullable: false),
                    is_terminal = table.Column<bool>(type: "bit", nullable: false),
                    color = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_case_statuses", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "cost_categories",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    code = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    title = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    parent_id = table.Column<long>(type: "bigint", nullable: true),
                    sort_order = table.Column<short>(type: "smallint", nullable: false),
                    is_active = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cost_categories", x => x.id);
                    table.ForeignKey(
                        name: "FK_cost_categories_cost_categories_parent_id",
                        column: x => x.parent_id,
                        principalTable: "cost_categories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "crops",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    code = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    title = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    is_active = table.Column<bool>(type: "bit", nullable: false),
                    meta = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_crops", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "lookups",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    domain = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    title = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    sort_order = table.Column<short>(type: "smallint", nullable: false),
                    is_active = table.Column<bool>(type: "bit", nullable: false),
                    meta = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_lookups", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "regions",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    parent_id = table.Column<long>(type: "bigint", nullable: true),
                    level = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    name = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_regions", x => x.id);
                    table.CheckConstraint("ck_regions_level", "[level] IN ('province','city','village')");
                    table.ForeignKey(
                        name: "FK_regions_regions_parent_id",
                        column: x => x.parent_id,
                        principalTable: "regions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Code = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsSystem = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "sales",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    lot_code = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    buyer_title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    sold_at = table.Column<DateTime>(type: "date", nullable: false),
                    price_per_kg_rial = table.Column<long>(type: "bigint", nullable: true),
                    total_rial = table.Column<long>(type: "bigint", nullable: true),
                    grade_title = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sales", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "suppliers",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    contact_name = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    category = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    is_active = table.Column<bool>(type: "bit", nullable: false),
                    meta = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_suppliers", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "tracking_sequences",
                columns: table => new
                {
                    jalali_year = table.Column<int>(type: "int", nullable: false),
                    last_seq = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tracking_sequences", x => x.jalali_year);
                });

            migrationBuilder.CreateTable(
                name: "units",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    title = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    dimension = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_units", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    phone = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    full_name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    is_active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    last_login_at = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_users", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "case_status_transitions",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    to_status_id = table.Column<long>(type: "bigint", nullable: false),
                    allowed_role_codes = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    is_automatic = table.Column<bool>(type: "bit", nullable: false),
                    note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    from_status_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_case_status_transitions", x => x.id);
                    table.ForeignKey(
                        name: "FK_case_status_transitions_case_statuses_from_status_id",
                        column: x => x.from_status_id,
                        principalTable: "case_statuses",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_case_status_transitions_case_statuses_to_status_id",
                        column: x => x.to_status_id,
                        principalTable: "case_statuses",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "varieties",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    code = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    title = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    is_active = table.Column<bool>(type: "bit", nullable: false),
                    meta = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    crop_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_varieties", x => x.id);
                    table.ForeignKey(
                        name: "FK_varieties_crops_crop_id",
                        column: x => x.crop_id,
                        principalTable: "crops",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "checklist_templates",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    crop_id = table.Column<long>(type: "bigint", nullable: true),
                    visit_type_id = table.Column<long>(type: "bigint", nullable: true),
                    is_active = table.Column<bool>(type: "bit", nullable: false),
                    meta = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_checklist_templates", x => x.id);
                    table.ForeignKey(
                        name: "FK_checklist_templates_crops_crop_id",
                        column: x => x.crop_id,
                        principalTable: "crops",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_checklist_templates_lookups_visit_type_id",
                        column: x => x.visit_type_id,
                        principalTable: "lookups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "catalog_items",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    code = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    item_type_id = table.Column<long>(type: "bigint", nullable: false),
                    default_unit_id = table.Column<long>(type: "bigint", nullable: true),
                    ref_price_rial = table.Column<long>(type: "bigint", nullable: true),
                    price_source_id = table.Column<long>(type: "bigint", nullable: true),
                    price_updated_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    is_active = table.Column<bool>(type: "bit", nullable: false),
                    meta = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_catalog_items", x => x.id);
                    table.ForeignKey(
                        name: "FK_catalog_items_lookups_item_type_id",
                        column: x => x.item_type_id,
                        principalTable: "lookups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_catalog_items_lookups_price_source_id",
                        column: x => x.price_source_id,
                        principalTable: "lookups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_catalog_items_units_default_unit_id",
                        column: x => x.default_unit_id,
                        principalTable: "units",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "attachments",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    entity_type = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    entity_id = table.Column<long>(type: "bigint", nullable: false),
                    file_path = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false),
                    original_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    mime_type = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    size_bytes = table.Column<long>(type: "bigint", nullable: true),
                    gps = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    taken_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    uploaded_by = table.Column<long>(type: "bigint", nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_attachments", x => x.id);
                    table.ForeignKey(
                        name: "FK_attachments_users_uploaded_by",
                        column: x => x.uploaded_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "coop_memberships",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    farmer_user_id = table.Column<long>(type: "bigint", nullable: false),
                    coop_title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    member_no = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    joined_at = table.Column<DateTime>(type: "date", nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_coop_memberships", x => x.id);
                    table.ForeignKey(
                        name: "FK_coop_memberships_users_farmer_user_id",
                        column: x => x.farmer_user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "expert_profiles",
                columns: table => new
                {
                    user_id = table.Column<long>(type: "bigint", nullable: false),
                    specialty = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    max_active_cases = table.Column<short>(type: "smallint", nullable: false),
                    max_daily_visits = table.Column<short>(type: "smallint", nullable: false),
                    is_active = table.Column<bool>(type: "bit", nullable: false),
                    meta = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_expert_profiles", x => x.user_id);
                    table.ForeignKey(
                        name: "FK_expert_profiles_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "farmer_profiles",
                columns: table => new
                {
                    user_id = table.Column<long>(type: "bigint", nullable: false),
                    national_id = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    postal_code = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    fixed_phone = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    region_id = table.Column<long>(type: "bigint", nullable: true),
                    village = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    bank_name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    sheba = table.Column<string>(type: "nvarchar(26)", maxLength: 26, nullable: true),
                    account_no = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    meta = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_farmer_profiles", x => x.user_id);
                    table.ForeignKey(
                        name: "FK_farmer_profiles_regions_region_id",
                        column: x => x.region_id,
                        principalTable: "regions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_farmer_profiles_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "notifications",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    recipient_user_id = table.Column<long>(type: "bigint", nullable: false),
                    title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    body = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    channel_id = table.Column<long>(type: "bigint", nullable: false),
                    entity_type = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    entity_id = table.Column<long>(type: "bigint", nullable: true),
                    read_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    sent_at = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_notifications", x => x.id);
                    table.ForeignKey(
                        name: "FK_notifications_lookups_channel_id",
                        column: x => x.channel_id,
                        principalTable: "lookups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_notifications_users_recipient_user_id",
                        column: x => x.recipient_user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "plots",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    farmer_user_id = table.Column<long>(type: "bigint", nullable: false),
                    title = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    region_id = table.Column<long>(type: "bigint", nullable: true),
                    address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    geojson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    area_hectares = table.Column<decimal>(type: "decimal(10,4)", precision: 10, scale: 4, nullable: false),
                    area_source = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    soil_texture = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    water_source_id = table.Column<long>(type: "bigint", nullable: true),
                    irrigation_type_id = table.Column<long>(type: "bigint", nullable: true),
                    water_quota_m3 = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: true),
                    is_active = table.Column<bool>(type: "bit", nullable: false),
                    meta = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_plots", x => x.id);
                    table.CheckConstraint("ck_plots_area_source", "[area_source] IN ('computed','manual')");
                    table.ForeignKey(
                        name: "FK_plots_lookups_irrigation_type_id",
                        column: x => x.irrigation_type_id,
                        principalTable: "lookups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_plots_lookups_water_source_id",
                        column: x => x.water_source_id,
                        principalTable: "lookups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_plots_regions_region_id",
                        column: x => x.region_id,
                        principalTable: "regions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_plots_users_farmer_user_id",
                        column: x => x.farmer_user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "procurement_batches",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    batch_code = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    supplier_id = table.Column<long>(type: "bigint", nullable: true),
                    status_id = table.Column<long>(type: "bigint", nullable: false),
                    requested_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    expected_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    created_by = table.Column<long>(type: "bigint", nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_procurement_batches", x => x.id);
                    table.ForeignKey(
                        name: "FK_procurement_batches_lookups_status_id",
                        column: x => x.status_id,
                        principalTable: "lookups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_procurement_batches_suppliers_supplier_id",
                        column: x => x.supplier_id,
                        principalTable: "suppliers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_procurement_batches_users_created_by",
                        column: x => x.created_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "checklist_template_items",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    sort_order = table.Column<short>(type: "smallint", nullable: false),
                    answer_type_id = table.Column<long>(type: "bigint", nullable: false),
                    unit_id = table.Column<long>(type: "bigint", nullable: true),
                    is_required = table.Column<bool>(type: "bit", nullable: false),
                    template_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_checklist_template_items", x => x.id);
                    table.ForeignKey(
                        name: "FK_checklist_template_items_checklist_templates_template_id",
                        column: x => x.template_id,
                        principalTable: "checklist_templates",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_checklist_template_items_lookups_answer_type_id",
                        column: x => x.answer_type_id,
                        principalTable: "lookups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_checklist_template_items_units_unit_id",
                        column: x => x.unit_id,
                        principalTable: "units",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "expert_regions",
                columns: table => new
                {
                    region_id = table.Column<long>(type: "bigint", nullable: false),
                    expert_user_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_expert_regions", x => new { x.expert_user_id, x.region_id });
                    table.ForeignKey(
                        name: "FK_expert_regions_expert_profiles_expert_user_id",
                        column: x => x.expert_user_id,
                        principalTable: "expert_profiles",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_expert_regions_regions_region_id",
                        column: x => x.region_id,
                        principalTable: "regions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "cases",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    tracking_code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    farmer_user_id = table.Column<long>(type: "bigint", nullable: false),
                    plot_id = table.Column<long>(type: "bigint", nullable: false),
                    crop_id = table.Column<long>(type: "bigint", nullable: false),
                    variety_id = table.Column<long>(type: "bigint", nullable: true),
                    season_year = table.Column<int>(type: "int", nullable: false),
                    planting_date = table.Column<DateOnly>(type: "date", nullable: true),
                    area_hectares = table.Column<decimal>(type: "decimal(10,4)", precision: 10, scale: 4, nullable: false),
                    current_status_id = table.Column<long>(type: "bigint", nullable: false),
                    assigned_expert_id = table.Column<long>(type: "bigint", nullable: true),
                    assignment_source_id = table.Column<long>(type: "bigint", nullable: true),
                    assigned_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    response_deadline = table.Column<DateTime>(type: "datetime2", nullable: true),
                    commission_rate = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: true),
                    status_changed_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    meta = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cases", x => x.id);
                    table.CheckConstraint("ck_cases_season_year", "season_year BETWEEN 1390 AND 1450");
                    table.ForeignKey(
                        name: "FK_cases_case_statuses_current_status_id",
                        column: x => x.current_status_id,
                        principalTable: "case_statuses",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_cases_crops_crop_id",
                        column: x => x.crop_id,
                        principalTable: "crops",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_cases_lookups_assignment_source_id",
                        column: x => x.assignment_source_id,
                        principalTable: "lookups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_cases_plots_plot_id",
                        column: x => x.plot_id,
                        principalTable: "plots",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_cases_users_assigned_expert_id",
                        column: x => x.assigned_expert_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_cases_users_farmer_user_id",
                        column: x => x.farmer_user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_cases_varieties_variety_id",
                        column: x => x.variety_id,
                        principalTable: "varieties",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "soil_tests",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    plot_id = table.Column<long>(type: "bigint", nullable: false),
                    tested_at = table.Column<DateOnly>(type: "date", nullable: false),
                    lab_name = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    @params = table.Column<string>(name: "params", type: "nvarchar(max)", nullable: false),
                    summary = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    created_by = table.Column<long>(type: "bigint", nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_soil_tests", x => x.id);
                    table.ForeignKey(
                        name: "FK_soil_tests_plots_plot_id",
                        column: x => x.plot_id,
                        principalTable: "plots",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_soil_tests_users_created_by",
                        column: x => x.created_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "weather_observations",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    plot_id = table.Column<long>(type: "bigint", nullable: false),
                    observed_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    temperature_c = table.Column<decimal>(type: "decimal(5,1)", precision: 5, scale: 1, nullable: true),
                    humidity_percent = table.Column<decimal>(type: "decimal(5,1)", precision: 5, scale: 1, nullable: true),
                    rainfall_mm = table.Column<decimal>(type: "decimal(8,2)", precision: 8, scale: 2, nullable: true),
                    wind_speed_ms = table.Column<decimal>(type: "decimal(5,1)", precision: 5, scale: 1, nullable: true),
                    note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    created_by = table.Column<long>(type: "bigint", nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_weather_observations", x => x.id);
                    table.ForeignKey(
                        name: "FK_weather_observations_plots_plot_id",
                        column: x => x.plot_id,
                        principalTable: "plots",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_weather_observations_users_created_by",
                        column: x => x.created_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "supplier_invoices",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    batch_id = table.Column<long>(type: "bigint", nullable: false),
                    invoice_no = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    issued_at = table.Column<DateTime>(type: "date", nullable: false),
                    total_rial = table.Column<long>(type: "bigint", nullable: false),
                    status_id = table.Column<long>(type: "bigint", nullable: false),
                    meta = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_supplier_invoices", x => x.id);
                    table.ForeignKey(
                        name: "FK_supplier_invoices_lookups_status_id",
                        column: x => x.status_id,
                        principalTable: "lookups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_supplier_invoices_procurement_batches_batch_id",
                        column: x => x.batch_id,
                        principalTable: "procurement_batches",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "case_assignments",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    expert_id = table.Column<long>(type: "bigint", nullable: false),
                    source_id = table.Column<long>(type: "bigint", nullable: true),
                    assigned_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    deadline = table.Column<DateTime>(type: "datetime2", nullable: false),
                    responded_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    outcome_id = table.Column<long>(type: "bigint", nullable: true),
                    note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    case_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_case_assignments", x => x.id);
                    table.ForeignKey(
                        name: "FK_case_assignments_cases_case_id",
                        column: x => x.case_id,
                        principalTable: "cases",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_case_assignments_lookups_outcome_id",
                        column: x => x.outcome_id,
                        principalTable: "lookups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_case_assignments_lookups_source_id",
                        column: x => x.source_id,
                        principalTable: "lookups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_case_assignments_users_expert_id",
                        column: x => x.expert_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "case_notes",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    author_id = table.Column<long>(type: "bigint", nullable: false),
                    body = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    case_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_case_notes", x => x.id);
                    table.ForeignKey(
                        name: "FK_case_notes_cases_case_id",
                        column: x => x.case_id,
                        principalTable: "cases",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_case_notes_users_author_id",
                        column: x => x.author_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "case_status_logs",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    from_status_id = table.Column<long>(type: "bigint", nullable: true),
                    to_status_id = table.Column<long>(type: "bigint", nullable: false),
                    changed_by = table.Column<long>(type: "bigint", nullable: true),
                    changed_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    is_automatic = table.Column<bool>(type: "bit", nullable: false),
                    note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    case_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_case_status_logs", x => x.id);
                    table.ForeignKey(
                        name: "FK_case_status_logs_case_statuses_from_status_id",
                        column: x => x.from_status_id,
                        principalTable: "case_statuses",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_case_status_logs_case_statuses_to_status_id",
                        column: x => x.to_status_id,
                        principalTable: "case_statuses",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_case_status_logs_cases_case_id",
                        column: x => x.case_id,
                        principalTable: "cases",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_case_status_logs_users_changed_by",
                        column: x => x.changed_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "contracts",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    case_id = table.Column<long>(type: "bigint", nullable: false),
                    farmer_user_id = table.Column<long>(type: "bigint", nullable: false),
                    expert_user_id = table.Column<long>(type: "bigint", nullable: false),
                    title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    total_amount_rial = table.Column<long>(type: "bigint", nullable: false),
                    commission_rate = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: true),
                    status_id = table.Column<long>(type: "bigint", nullable: false),
                    start_date = table.Column<DateOnly>(type: "date", nullable: true),
                    end_date = table.Column<DateOnly>(type: "date", nullable: true),
                    bank_name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    guarantee_number = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    guarantee_amount_rial = table.Column<long>(type: "bigint", nullable: true),
                    guarantee_valid_until = table.Column<DateOnly>(type: "date", nullable: true),
                    note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_contracts", x => x.id);
                    table.ForeignKey(
                        name: "FK_contracts_cases_case_id",
                        column: x => x.case_id,
                        principalTable: "cases",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_contracts_lookups_status_id",
                        column: x => x.status_id,
                        principalTable: "lookups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_contracts_users_expert_user_id",
                        column: x => x.expert_user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_contracts_users_farmer_user_id",
                        column: x => x.farmer_user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "deliveries",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    case_id = table.Column<long>(type: "bigint", nullable: false),
                    batch_id = table.Column<long>(type: "bigint", nullable: true),
                    status_id = table.Column<long>(type: "bigint", nullable: false),
                    delivered_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    received_by = table.Column<long>(type: "bigint", nullable: true),
                    confirmed_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    carrier = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    vehicle_plate = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    transport_cost_rial = table.Column<long>(type: "bigint", nullable: false),
                    note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_deliveries", x => x.id);
                    table.ForeignKey(
                        name: "FK_deliveries_cases_case_id",
                        column: x => x.case_id,
                        principalTable: "cases",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_deliveries_lookups_status_id",
                        column: x => x.status_id,
                        principalTable: "lookups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_deliveries_procurement_batches_batch_id",
                        column: x => x.batch_id,
                        principalTable: "procurement_batches",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_deliveries_users_received_by",
                        column: x => x.received_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "harvest_records",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    case_id = table.Column<long>(type: "bigint", nullable: false),
                    weighed_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    center_title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    gross_kg = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: true),
                    tare_kg = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: true),
                    net_kg = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: true),
                    moisture_pct = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: true),
                    grade_title = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    recorded_by = table.Column<long>(type: "bigint", nullable: true),
                    note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_harvest_records", x => x.id);
                    table.ForeignKey(
                        name: "FK_harvest_records_cases_case_id",
                        column: x => x.case_id,
                        principalTable: "cases",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_harvest_records_users_recorded_by",
                        column: x => x.recorded_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "insurance_policies",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    case_id = table.Column<long>(type: "bigint", nullable: false),
                    company_name = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    policy_no = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    coverage_start = table.Column<DateTime>(type: "date", nullable: true),
                    coverage_end = table.Column<DateTime>(type: "date", nullable: true),
                    premium_rial = table.Column<long>(type: "bigint", nullable: true),
                    status_id = table.Column<long>(type: "bigint", nullable: false),
                    meta = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_insurance_policies", x => x.id);
                    table.ForeignKey(
                        name: "FK_insurance_policies_cases_case_id",
                        column: x => x.case_id,
                        principalTable: "cases",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_insurance_policies_lookups_status_id",
                        column: x => x.status_id,
                        principalTable: "lookups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "plan_versions",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    case_id = table.Column<long>(type: "bigint", nullable: false),
                    version_no = table.Column<int>(type: "int", nullable: false),
                    status_id = table.Column<long>(type: "bigint", nullable: false),
                    prepared_by = table.Column<long>(type: "bigint", nullable: true),
                    prepared_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    plot_snapshot = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    total_estimated_cost_rial = table.Column<long>(type: "bigint", nullable: false),
                    expected_yield_min_ton_ha = table.Column<decimal>(type: "decimal(6,2)", precision: 6, scale: 2, nullable: true),
                    expected_total_kg = table.Column<decimal>(type: "decimal(14,2)", precision: 14, scale: 2, nullable: true),
                    harvest_window_from = table.Column<DateOnly>(type: "date", nullable: true),
                    harvest_window_to = table.Column<DateOnly>(type: "date", nullable: true),
                    summary = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_plan_versions", x => x.id);
                    table.ForeignKey(
                        name: "FK_plan_versions_cases_case_id",
                        column: x => x.case_id,
                        principalTable: "cases",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_plan_versions_lookups_status_id",
                        column: x => x.status_id,
                        principalTable: "lookups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_plan_versions_users_prepared_by",
                        column: x => x.prepared_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "reminders",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    user_id = table.Column<long>(type: "bigint", nullable: false),
                    case_id = table.Column<long>(type: "bigint", nullable: true),
                    reminder_type_id = table.Column<long>(type: "bigint", nullable: false),
                    ref_entity_type = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    ref_entity_id = table.Column<long>(type: "bigint", nullable: true),
                    due_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    status_id = table.Column<long>(type: "bigint", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_reminders", x => x.id);
                    table.ForeignKey(
                        name: "FK_reminders_cases_case_id",
                        column: x => x.case_id,
                        principalTable: "cases",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_reminders_lookups_reminder_type_id",
                        column: x => x.reminder_type_id,
                        principalTable: "lookups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_reminders_lookups_status_id",
                        column: x => x.status_id,
                        principalTable: "lookups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_reminders_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "sale_allocations",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    case_id = table.Column<long>(type: "bigint", nullable: false),
                    allocated_kg = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                    allocated_rial = table.Column<long>(type: "bigint", nullable: true),
                    note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    sale_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sale_allocations", x => x.id);
                    table.ForeignKey(
                        name: "FK_sale_allocations_cases_case_id",
                        column: x => x.case_id,
                        principalTable: "cases",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_sale_allocations_sales_sale_id",
                        column: x => x.sale_id,
                        principalTable: "sales",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "settlements",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    case_id = table.Column<long>(type: "bigint", nullable: false),
                    gross_sale_rial = table.Column<long>(type: "bigint", nullable: false),
                    total_costs_rial = table.Column<long>(type: "bigint", nullable: false),
                    commission_rial = table.Column<long>(type: "bigint", nullable: false),
                    farmer_share_rial = table.Column<long>(type: "bigint", nullable: false),
                    settlement_type_id = table.Column<long>(type: "bigint", nullable: false),
                    status_id = table.Column<long>(type: "bigint", nullable: false),
                    settled_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    created_by = table.Column<long>(type: "bigint", nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_settlements", x => x.id);
                    table.ForeignKey(
                        name: "FK_settlements_cases_case_id",
                        column: x => x.case_id,
                        principalTable: "cases",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_settlements_lookups_settlement_type_id",
                        column: x => x.settlement_type_id,
                        principalTable: "lookups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_settlements_lookups_status_id",
                        column: x => x.status_id,
                        principalTable: "lookups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_settlements_users_created_by",
                        column: x => x.created_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "visit_schedules",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    case_id = table.Column<long>(type: "bigint", nullable: false),
                    visit_type_id = table.Column<long>(type: "bigint", nullable: false),
                    checklist_template_id = table.Column<long>(type: "bigint", nullable: true),
                    scheduled_for = table.Column<DateTime>(type: "datetime2", nullable: false),
                    status_id = table.Column<long>(type: "bigint", nullable: false),
                    created_by = table.Column<long>(type: "bigint", nullable: true),
                    note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_visit_schedules", x => x.id);
                    table.ForeignKey(
                        name: "FK_visit_schedules_cases_case_id",
                        column: x => x.case_id,
                        principalTable: "cases",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_visit_schedules_checklist_templates_checklist_template_id",
                        column: x => x.checklist_template_id,
                        principalTable: "checklist_templates",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_visit_schedules_lookups_status_id",
                        column: x => x.status_id,
                        principalTable: "lookups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_visit_schedules_lookups_visit_type_id",
                        column: x => x.visit_type_id,
                        principalTable: "lookups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_visit_schedules_users_created_by",
                        column: x => x.created_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "payments",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    case_id = table.Column<long>(type: "bigint", nullable: false),
                    amount_rial = table.Column<long>(type: "bigint", nullable: false),
                    method_id = table.Column<long>(type: "bigint", nullable: true),
                    reference_no = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    paid_at = table.Column<DateTime>(type: "date", nullable: false),
                    note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    created_by = table.Column<long>(type: "bigint", nullable: true),
                    invoice_id = table.Column<long>(type: "bigint", nullable: true),
                    payee_title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    payee_type_id = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_payments", x => x.id);
                    table.CheckConstraint("ck_payments_amount", "amount_rial > 0");
                    table.ForeignKey(
                        name: "FK_payments_cases_case_id",
                        column: x => x.case_id,
                        principalTable: "cases",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_payments_lookups_method_id",
                        column: x => x.method_id,
                        principalTable: "lookups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_payments_lookups_payee_type_id",
                        column: x => x.payee_type_id,
                        principalTable: "lookups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_payments_supplier_invoices_invoice_id",
                        column: x => x.invoice_id,
                        principalTable: "supplier_invoices",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_payments_users_created_by",
                        column: x => x.created_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "plan_approvals",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    approver_role = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    approved_by = table.Column<long>(type: "bigint", nullable: true),
                    decided_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    decision_id = table.Column<long>(type: "bigint", nullable: true),
                    comment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    plan_version_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_plan_approvals", x => x.id);
                    table.CheckConstraint("ck_plan_approvals_role", "[approver_role] IN ('expert','farmer')");
                    table.ForeignKey(
                        name: "FK_plan_approvals_lookups_decision_id",
                        column: x => x.decision_id,
                        principalTable: "lookups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_plan_approvals_plan_versions_plan_version_id",
                        column: x => x.plan_version_id,
                        principalTable: "plan_versions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_plan_approvals_users_approved_by",
                        column: x => x.approved_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "plan_phases",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    sort_order = table.Column<short>(type: "smallint", nullable: false),
                    plan_version_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_plan_phases", x => x.id);
                    table.ForeignKey(
                        name: "FK_plan_phases_plan_versions_plan_version_id",
                        column: x => x.plan_version_id,
                        principalTable: "plan_versions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "field_visits",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    case_id = table.Column<long>(type: "bigint", nullable: false),
                    visit_schedule_id = table.Column<long>(type: "bigint", nullable: true),
                    expert_id = table.Column<long>(type: "bigint", nullable: false),
                    visited_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    growth_stage_id = table.Column<long>(type: "bigint", nullable: true),
                    overall_summary = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_field_visits", x => x.id);
                    table.ForeignKey(
                        name: "FK_field_visits_cases_case_id",
                        column: x => x.case_id,
                        principalTable: "cases",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_field_visits_lookups_growth_stage_id",
                        column: x => x.growth_stage_id,
                        principalTable: "lookups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_field_visits_users_expert_id",
                        column: x => x.expert_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_field_visits_visit_schedules_visit_schedule_id",
                        column: x => x.visit_schedule_id,
                        principalTable: "visit_schedules",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "escrow_accounts",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    case_id = table.Column<long>(type: "bigint", nullable: false),
                    payment_id = table.Column<long>(type: "bigint", nullable: true),
                    farmer_user_id = table.Column<long>(type: "bigint", nullable: false),
                    expert_user_id = table.Column<long>(type: "bigint", nullable: false),
                    held_amount_rial = table.Column<long>(type: "bigint", nullable: false),
                    commission_rate = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    commission_amount_rial = table.Column<long>(type: "bigint", nullable: false),
                    payout_amount_rial = table.Column<long>(type: "bigint", nullable: false),
                    status_id = table.Column<long>(type: "bigint", nullable: false),
                    opened_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    released_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    refunded_at = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_escrow_accounts", x => x.id);
                    table.ForeignKey(
                        name: "FK_escrow_accounts_cases_case_id",
                        column: x => x.case_id,
                        principalTable: "cases",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_escrow_accounts_lookups_status_id",
                        column: x => x.status_id,
                        principalTable: "lookups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_escrow_accounts_payments_payment_id",
                        column: x => x.payment_id,
                        principalTable: "payments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_escrow_accounts_users_expert_user_id",
                        column: x => x.expert_user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_escrow_accounts_users_farmer_user_id",
                        column: x => x.farmer_user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "plan_lines",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    phase_id = table.Column<long>(type: "bigint", nullable: true),
                    line_type = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    catalog_item_id = table.Column<long>(type: "bigint", nullable: true),
                    title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    quantity = table.Column<decimal>(type: "decimal(12,3)", precision: 12, scale: 3, nullable: false),
                    qty_basis_id = table.Column<long>(type: "bigint", nullable: false),
                    unit_id = table.Column<long>(type: "bigint", nullable: false),
                    supply_method_id = table.Column<long>(type: "bigint", nullable: true),
                    responsible_id = table.Column<long>(type: "bigint", nullable: false),
                    planned_date = table.Column<DateOnly>(type: "date", nullable: true),
                    planned_end_date = table.Column<DateOnly>(type: "date", nullable: true),
                    estimated_cost_rial = table.Column<long>(type: "bigint", nullable: false),
                    expert_note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    status_id = table.Column<long>(type: "bigint", nullable: false),
                    actual_qty = table.Column<decimal>(type: "decimal(12,3)", precision: 12, scale: 3, nullable: true),
                    actual_cost_rial = table.Column<long>(type: "bigint", nullable: true),
                    executed_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    executed_by = table.Column<long>(type: "bigint", nullable: true),
                    sort_order = table.Column<short>(type: "smallint", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    plan_version_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_plan_lines", x => x.id);
                    table.CheckConstraint("ck_plan_lines_estimated_cost", "estimated_cost_rial >= 0");
                    table.CheckConstraint("ck_plan_lines_line_type", "[line_type] IN ('item','action')");
                    table.CheckConstraint("ck_plan_lines_quantity", "quantity > 0");
                    table.ForeignKey(
                        name: "FK_plan_lines_catalog_items_catalog_item_id",
                        column: x => x.catalog_item_id,
                        principalTable: "catalog_items",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_plan_lines_lookups_qty_basis_id",
                        column: x => x.qty_basis_id,
                        principalTable: "lookups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_plan_lines_lookups_responsible_id",
                        column: x => x.responsible_id,
                        principalTable: "lookups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_plan_lines_lookups_status_id",
                        column: x => x.status_id,
                        principalTable: "lookups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_plan_lines_lookups_supply_method_id",
                        column: x => x.supply_method_id,
                        principalTable: "lookups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_plan_lines_plan_phases_phase_id",
                        column: x => x.phase_id,
                        principalTable: "plan_phases",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_plan_lines_plan_versions_plan_version_id",
                        column: x => x.plan_version_id,
                        principalTable: "plan_versions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_plan_lines_units_unit_id",
                        column: x => x.unit_id,
                        principalTable: "units",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_plan_lines_users_executed_by",
                        column: x => x.executed_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "case_recommendations",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    case_id = table.Column<long>(type: "bigint", nullable: false),
                    visit_id = table.Column<long>(type: "bigint", nullable: true),
                    author_id = table.Column<long>(type: "bigint", nullable: false),
                    body = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    notify_manager = table.Column<bool>(type: "bit", nullable: false),
                    notify_farmer = table.Column<bool>(type: "bit", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_case_recommendations", x => x.id);
                    table.ForeignKey(
                        name: "FK_case_recommendations_cases_case_id",
                        column: x => x.case_id,
                        principalTable: "cases",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_case_recommendations_field_visits_visit_id",
                        column: x => x.visit_id,
                        principalTable: "field_visits",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_case_recommendations_users_author_id",
                        column: x => x.author_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "visit_answers",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    template_item_id = table.Column<long>(type: "bigint", nullable: true),
                    question_text = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    answer_type_id = table.Column<long>(type: "bigint", nullable: false),
                    rating_id = table.Column<long>(type: "bigint", nullable: true),
                    bool_value = table.Column<bool>(type: "bit", nullable: true),
                    numeric_value = table.Column<decimal>(type: "decimal(12,3)", precision: 12, scale: 3, nullable: true),
                    unit_id = table.Column<long>(type: "bigint", nullable: true),
                    text_value = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    visit_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_visit_answers", x => x.id);
                    table.CheckConstraint("ck_visit_answer_source", "template_item_id IS NOT NULL OR question_text IS NOT NULL");
                    table.ForeignKey(
                        name: "FK_visit_answers_checklist_template_items_template_item_id",
                        column: x => x.template_item_id,
                        principalTable: "checklist_template_items",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_visit_answers_field_visits_visit_id",
                        column: x => x.visit_id,
                        principalTable: "field_visits",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_visit_answers_lookups_answer_type_id",
                        column: x => x.answer_type_id,
                        principalTable: "lookups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_visit_answers_lookups_rating_id",
                        column: x => x.rating_id,
                        principalTable: "lookups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_visit_answers_units_unit_id",
                        column: x => x.unit_id,
                        principalTable: "units",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "batch_lines",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    plan_line_id = table.Column<long>(type: "bigint", nullable: false),
                    quantity = table.Column<decimal>(type: "decimal(12,3)", precision: 12, scale: 3, nullable: false),
                    unit_id = table.Column<long>(type: "bigint", nullable: true),
                    unit_price_rial = table.Column<long>(type: "bigint", nullable: true),
                    line_total_rial = table.Column<long>(type: "bigint", nullable: true),
                    note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    batch_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_batch_lines", x => x.id);
                    table.CheckConstraint("ck_batch_lines_quantity", "quantity > 0");
                    table.ForeignKey(
                        name: "FK_batch_lines_plan_lines_plan_line_id",
                        column: x => x.plan_line_id,
                        principalTable: "plan_lines",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_batch_lines_procurement_batches_batch_id",
                        column: x => x.batch_id,
                        principalTable: "procurement_batches",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_batch_lines_units_unit_id",
                        column: x => x.unit_id,
                        principalTable: "units",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "cost_entries",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    case_id = table.Column<long>(type: "bigint", nullable: false),
                    plan_line_id = table.Column<long>(type: "bigint", nullable: true),
                    category_id = table.Column<long>(type: "bigint", nullable: false),
                    amount_rial = table.Column<long>(type: "bigint", nullable: false),
                    occurred_at = table.Column<DateTime>(type: "date", nullable: false),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    source_id = table.Column<long>(type: "bigint", nullable: true),
                    created_by = table.Column<long>(type: "bigint", nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cost_entries", x => x.id);
                    table.CheckConstraint("ck_cost_entries_amount", "amount_rial >= 0");
                    table.ForeignKey(
                        name: "FK_cost_entries_cases_case_id",
                        column: x => x.case_id,
                        principalTable: "cases",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_cost_entries_cost_categories_category_id",
                        column: x => x.category_id,
                        principalTable: "cost_categories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_cost_entries_lookups_source_id",
                        column: x => x.source_id,
                        principalTable: "lookups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_cost_entries_plan_lines_plan_line_id",
                        column: x => x.plan_line_id,
                        principalTable: "plan_lines",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_cost_entries_users_created_by",
                        column: x => x.created_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "delivery_items",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    plan_line_id = table.Column<long>(type: "bigint", nullable: true),
                    batch_line_id = table.Column<long>(type: "bigint", nullable: true),
                    quantity = table.Column<decimal>(type: "decimal(12,3)", precision: 12, scale: 3, nullable: false),
                    note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    delivery_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_delivery_items", x => x.id);
                    table.CheckConstraint("ck_delivery_item_ref", "plan_line_id IS NOT NULL OR batch_line_id IS NOT NULL");
                    table.CheckConstraint("ck_delivery_items_quantity", "quantity > 0");
                    table.ForeignKey(
                        name: "FK_delivery_items_batch_lines_batch_line_id",
                        column: x => x.batch_line_id,
                        principalTable: "batch_lines",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_delivery_items_deliveries_delivery_id",
                        column: x => x.delivery_id,
                        principalTable: "deliveries",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_delivery_items_plan_lines_plan_line_id",
                        column: x => x.plan_line_id,
                        principalTable: "plan_lines",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_attachments_uploaded_by",
                table: "attachments",
                column: "uploaded_by");

            migrationBuilder.CreateIndex(
                name: "IX_batch_lines_batch_id_plan_line_id",
                table: "batch_lines",
                columns: new[] { "batch_id", "plan_line_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_batch_lines_plan_line_id",
                table: "batch_lines",
                column: "plan_line_id");

            migrationBuilder.CreateIndex(
                name: "IX_batch_lines_unit_id",
                table: "batch_lines",
                column: "unit_id");

            migrationBuilder.CreateIndex(
                name: "IX_case_assignments_case_id",
                table: "case_assignments",
                column: "case_id");

            migrationBuilder.CreateIndex(
                name: "IX_case_assignments_expert_id",
                table: "case_assignments",
                column: "expert_id");

            migrationBuilder.CreateIndex(
                name: "IX_case_assignments_outcome_id",
                table: "case_assignments",
                column: "outcome_id");

            migrationBuilder.CreateIndex(
                name: "IX_case_assignments_source_id",
                table: "case_assignments",
                column: "source_id");

            migrationBuilder.CreateIndex(
                name: "IX_case_notes_author_id",
                table: "case_notes",
                column: "author_id");

            migrationBuilder.CreateIndex(
                name: "IX_case_notes_case_id",
                table: "case_notes",
                column: "case_id");

            migrationBuilder.CreateIndex(
                name: "IX_case_recommendations_author_id",
                table: "case_recommendations",
                column: "author_id");

            migrationBuilder.CreateIndex(
                name: "IX_case_recommendations_case_id",
                table: "case_recommendations",
                column: "case_id");

            migrationBuilder.CreateIndex(
                name: "IX_case_recommendations_visit_id",
                table: "case_recommendations",
                column: "visit_id");

            migrationBuilder.CreateIndex(
                name: "IX_case_status_logs_case_id",
                table: "case_status_logs",
                column: "case_id");

            migrationBuilder.CreateIndex(
                name: "IX_case_status_logs_changed_by",
                table: "case_status_logs",
                column: "changed_by");

            migrationBuilder.CreateIndex(
                name: "IX_case_status_logs_from_status_id",
                table: "case_status_logs",
                column: "from_status_id");

            migrationBuilder.CreateIndex(
                name: "IX_case_status_logs_to_status_id",
                table: "case_status_logs",
                column: "to_status_id");

            migrationBuilder.CreateIndex(
                name: "IX_case_status_transitions_from_status_id_to_status_id",
                table: "case_status_transitions",
                columns: new[] { "from_status_id", "to_status_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_case_status_transitions_to_status_id",
                table: "case_status_transitions",
                column: "to_status_id");

            migrationBuilder.CreateIndex(
                name: "IX_case_statuses_code",
                table: "case_statuses",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_cases_assigned_expert_id",
                table: "cases",
                column: "assigned_expert_id");

            migrationBuilder.CreateIndex(
                name: "IX_cases_assignment_source_id",
                table: "cases",
                column: "assignment_source_id");

            migrationBuilder.CreateIndex(
                name: "IX_cases_crop_id",
                table: "cases",
                column: "crop_id");

            migrationBuilder.CreateIndex(
                name: "IX_cases_current_status_id",
                table: "cases",
                column: "current_status_id");

            migrationBuilder.CreateIndex(
                name: "IX_cases_farmer_user_id",
                table: "cases",
                column: "farmer_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_cases_plot_id_season_year",
                table: "cases",
                columns: new[] { "plot_id", "season_year" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_cases_tracking_code",
                table: "cases",
                column: "tracking_code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_cases_variety_id",
                table: "cases",
                column: "variety_id");

            migrationBuilder.CreateIndex(
                name: "IX_catalog_items_code",
                table: "catalog_items",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_catalog_items_default_unit_id",
                table: "catalog_items",
                column: "default_unit_id");

            migrationBuilder.CreateIndex(
                name: "IX_catalog_items_item_type_id",
                table: "catalog_items",
                column: "item_type_id");

            migrationBuilder.CreateIndex(
                name: "IX_catalog_items_price_source_id",
                table: "catalog_items",
                column: "price_source_id");

            migrationBuilder.CreateIndex(
                name: "IX_checklist_template_items_answer_type_id",
                table: "checklist_template_items",
                column: "answer_type_id");

            migrationBuilder.CreateIndex(
                name: "IX_checklist_template_items_template_id",
                table: "checklist_template_items",
                column: "template_id");

            migrationBuilder.CreateIndex(
                name: "IX_checklist_template_items_unit_id",
                table: "checklist_template_items",
                column: "unit_id");

            migrationBuilder.CreateIndex(
                name: "IX_checklist_templates_crop_id",
                table: "checklist_templates",
                column: "crop_id");

            migrationBuilder.CreateIndex(
                name: "IX_checklist_templates_visit_type_id",
                table: "checklist_templates",
                column: "visit_type_id");

            migrationBuilder.CreateIndex(
                name: "IX_contracts_case_id",
                table: "contracts",
                column: "case_id");

            migrationBuilder.CreateIndex(
                name: "IX_contracts_expert_user_id",
                table: "contracts",
                column: "expert_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_contracts_farmer_user_id",
                table: "contracts",
                column: "farmer_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_contracts_status_id",
                table: "contracts",
                column: "status_id");

            migrationBuilder.CreateIndex(
                name: "IX_coop_memberships_farmer_user_id",
                table: "coop_memberships",
                column: "farmer_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_cost_categories_code",
                table: "cost_categories",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_cost_categories_parent_id",
                table: "cost_categories",
                column: "parent_id");

            migrationBuilder.CreateIndex(
                name: "IX_cost_entries_case_id",
                table: "cost_entries",
                column: "case_id");

            migrationBuilder.CreateIndex(
                name: "IX_cost_entries_category_id",
                table: "cost_entries",
                column: "category_id");

            migrationBuilder.CreateIndex(
                name: "IX_cost_entries_created_by",
                table: "cost_entries",
                column: "created_by");

            migrationBuilder.CreateIndex(
                name: "IX_cost_entries_plan_line_id",
                table: "cost_entries",
                column: "plan_line_id");

            migrationBuilder.CreateIndex(
                name: "IX_cost_entries_source_id",
                table: "cost_entries",
                column: "source_id");

            migrationBuilder.CreateIndex(
                name: "IX_crops_code",
                table: "crops",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_deliveries_batch_id",
                table: "deliveries",
                column: "batch_id");

            migrationBuilder.CreateIndex(
                name: "IX_deliveries_case_id",
                table: "deliveries",
                column: "case_id");

            migrationBuilder.CreateIndex(
                name: "IX_deliveries_received_by",
                table: "deliveries",
                column: "received_by");

            migrationBuilder.CreateIndex(
                name: "IX_deliveries_status_id",
                table: "deliveries",
                column: "status_id");

            migrationBuilder.CreateIndex(
                name: "IX_delivery_items_batch_line_id",
                table: "delivery_items",
                column: "batch_line_id");

            migrationBuilder.CreateIndex(
                name: "IX_delivery_items_delivery_id",
                table: "delivery_items",
                column: "delivery_id");

            migrationBuilder.CreateIndex(
                name: "IX_delivery_items_plan_line_id",
                table: "delivery_items",
                column: "plan_line_id");

            migrationBuilder.CreateIndex(
                name: "IX_escrow_accounts_case_id",
                table: "escrow_accounts",
                column: "case_id");

            migrationBuilder.CreateIndex(
                name: "IX_escrow_accounts_expert_user_id",
                table: "escrow_accounts",
                column: "expert_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_escrow_accounts_farmer_user_id",
                table: "escrow_accounts",
                column: "farmer_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_escrow_accounts_payment_id",
                table: "escrow_accounts",
                column: "payment_id");

            migrationBuilder.CreateIndex(
                name: "IX_escrow_accounts_status_id",
                table: "escrow_accounts",
                column: "status_id");

            migrationBuilder.CreateIndex(
                name: "IX_expert_regions_region_id",
                table: "expert_regions",
                column: "region_id");

            migrationBuilder.CreateIndex(
                name: "IX_farmer_profiles_region_id",
                table: "farmer_profiles",
                column: "region_id");

            migrationBuilder.CreateIndex(
                name: "IX_field_visits_case_id",
                table: "field_visits",
                column: "case_id");

            migrationBuilder.CreateIndex(
                name: "IX_field_visits_expert_id",
                table: "field_visits",
                column: "expert_id");

            migrationBuilder.CreateIndex(
                name: "IX_field_visits_growth_stage_id",
                table: "field_visits",
                column: "growth_stage_id");

            migrationBuilder.CreateIndex(
                name: "IX_field_visits_visit_schedule_id",
                table: "field_visits",
                column: "visit_schedule_id");

            migrationBuilder.CreateIndex(
                name: "IX_harvest_records_case_id",
                table: "harvest_records",
                column: "case_id");

            migrationBuilder.CreateIndex(
                name: "IX_harvest_records_recorded_by",
                table: "harvest_records",
                column: "recorded_by");

            migrationBuilder.CreateIndex(
                name: "IX_insurance_policies_case_id",
                table: "insurance_policies",
                column: "case_id");

            migrationBuilder.CreateIndex(
                name: "IX_insurance_policies_status_id",
                table: "insurance_policies",
                column: "status_id");

            migrationBuilder.CreateIndex(
                name: "IX_lookups_domain_code",
                table: "lookups",
                columns: new[] { "domain", "code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_notifications_channel_id",
                table: "notifications",
                column: "channel_id");

            migrationBuilder.CreateIndex(
                name: "IX_notifications_recipient_user_id",
                table: "notifications",
                column: "recipient_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_payments_case_id",
                table: "payments",
                column: "case_id");

            migrationBuilder.CreateIndex(
                name: "IX_payments_created_by",
                table: "payments",
                column: "created_by");

            migrationBuilder.CreateIndex(
                name: "IX_payments_invoice_id",
                table: "payments",
                column: "invoice_id");

            migrationBuilder.CreateIndex(
                name: "IX_payments_method_id",
                table: "payments",
                column: "method_id");

            migrationBuilder.CreateIndex(
                name: "IX_payments_payee_type_id",
                table: "payments",
                column: "payee_type_id");

            migrationBuilder.CreateIndex(
                name: "IX_plan_approvals_approved_by",
                table: "plan_approvals",
                column: "approved_by");

            migrationBuilder.CreateIndex(
                name: "IX_plan_approvals_decision_id",
                table: "plan_approvals",
                column: "decision_id");

            migrationBuilder.CreateIndex(
                name: "IX_plan_approvals_plan_version_id_approver_role",
                table: "plan_approvals",
                columns: new[] { "plan_version_id", "approver_role" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_plan_lines_catalog_item_id",
                table: "plan_lines",
                column: "catalog_item_id");

            migrationBuilder.CreateIndex(
                name: "IX_plan_lines_executed_by",
                table: "plan_lines",
                column: "executed_by");

            migrationBuilder.CreateIndex(
                name: "IX_plan_lines_phase_id",
                table: "plan_lines",
                column: "phase_id");

            migrationBuilder.CreateIndex(
                name: "IX_plan_lines_plan_version_id",
                table: "plan_lines",
                column: "plan_version_id");

            migrationBuilder.CreateIndex(
                name: "IX_plan_lines_qty_basis_id",
                table: "plan_lines",
                column: "qty_basis_id");

            migrationBuilder.CreateIndex(
                name: "IX_plan_lines_responsible_id",
                table: "plan_lines",
                column: "responsible_id");

            migrationBuilder.CreateIndex(
                name: "IX_plan_lines_status_id",
                table: "plan_lines",
                column: "status_id");

            migrationBuilder.CreateIndex(
                name: "IX_plan_lines_supply_method_id",
                table: "plan_lines",
                column: "supply_method_id");

            migrationBuilder.CreateIndex(
                name: "IX_plan_lines_unit_id",
                table: "plan_lines",
                column: "unit_id");

            migrationBuilder.CreateIndex(
                name: "IX_plan_phases_plan_version_id",
                table: "plan_phases",
                column: "plan_version_id");

            migrationBuilder.CreateIndex(
                name: "IX_plan_versions_case_id_version_no",
                table: "plan_versions",
                columns: new[] { "case_id", "version_no" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_plan_versions_prepared_by",
                table: "plan_versions",
                column: "prepared_by");

            migrationBuilder.CreateIndex(
                name: "IX_plan_versions_status_id",
                table: "plan_versions",
                column: "status_id");

            migrationBuilder.CreateIndex(
                name: "IX_plots_farmer_user_id",
                table: "plots",
                column: "farmer_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_plots_irrigation_type_id",
                table: "plots",
                column: "irrigation_type_id");

            migrationBuilder.CreateIndex(
                name: "IX_plots_region_id",
                table: "plots",
                column: "region_id");

            migrationBuilder.CreateIndex(
                name: "IX_plots_water_source_id",
                table: "plots",
                column: "water_source_id");

            migrationBuilder.CreateIndex(
                name: "IX_procurement_batches_batch_code",
                table: "procurement_batches",
                column: "batch_code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_procurement_batches_created_by",
                table: "procurement_batches",
                column: "created_by");

            migrationBuilder.CreateIndex(
                name: "IX_procurement_batches_status_id",
                table: "procurement_batches",
                column: "status_id");

            migrationBuilder.CreateIndex(
                name: "IX_procurement_batches_supplier_id",
                table: "procurement_batches",
                column: "supplier_id");

            migrationBuilder.CreateIndex(
                name: "IX_regions_parent_id",
                table: "regions",
                column: "parent_id");

            migrationBuilder.CreateIndex(
                name: "IX_reminders_case_id",
                table: "reminders",
                column: "case_id");

            migrationBuilder.CreateIndex(
                name: "IX_reminders_reminder_type_id",
                table: "reminders",
                column: "reminder_type_id");

            migrationBuilder.CreateIndex(
                name: "IX_reminders_status_id",
                table: "reminders",
                column: "status_id");

            migrationBuilder.CreateIndex(
                name: "IX_reminders_user_id",
                table: "reminders",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "IX_Roles_Code",
                table: "Roles",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_sale_allocations_case_id",
                table: "sale_allocations",
                column: "case_id");

            migrationBuilder.CreateIndex(
                name: "IX_sale_allocations_sale_id_case_id",
                table: "sale_allocations",
                columns: new[] { "sale_id", "case_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_sales_lot_code",
                table: "sales",
                column: "lot_code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_settlements_case_id",
                table: "settlements",
                column: "case_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_settlements_created_by",
                table: "settlements",
                column: "created_by");

            migrationBuilder.CreateIndex(
                name: "IX_settlements_settlement_type_id",
                table: "settlements",
                column: "settlement_type_id");

            migrationBuilder.CreateIndex(
                name: "IX_settlements_status_id",
                table: "settlements",
                column: "status_id");

            migrationBuilder.CreateIndex(
                name: "IX_soil_tests_created_by",
                table: "soil_tests",
                column: "created_by");

            migrationBuilder.CreateIndex(
                name: "IX_soil_tests_plot_id",
                table: "soil_tests",
                column: "plot_id");

            migrationBuilder.CreateIndex(
                name: "IX_supplier_invoices_batch_id",
                table: "supplier_invoices",
                column: "batch_id");

            migrationBuilder.CreateIndex(
                name: "IX_supplier_invoices_status_id",
                table: "supplier_invoices",
                column: "status_id");

            migrationBuilder.CreateIndex(
                name: "IX_units_code",
                table: "units",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_varieties_crop_id_code",
                table: "varieties",
                columns: new[] { "crop_id", "code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_visit_answers_answer_type_id",
                table: "visit_answers",
                column: "answer_type_id");

            migrationBuilder.CreateIndex(
                name: "IX_visit_answers_rating_id",
                table: "visit_answers",
                column: "rating_id");

            migrationBuilder.CreateIndex(
                name: "IX_visit_answers_template_item_id",
                table: "visit_answers",
                column: "template_item_id");

            migrationBuilder.CreateIndex(
                name: "IX_visit_answers_unit_id",
                table: "visit_answers",
                column: "unit_id");

            migrationBuilder.CreateIndex(
                name: "IX_visit_answers_visit_id",
                table: "visit_answers",
                column: "visit_id");

            migrationBuilder.CreateIndex(
                name: "IX_visit_schedules_case_id",
                table: "visit_schedules",
                column: "case_id");

            migrationBuilder.CreateIndex(
                name: "IX_visit_schedules_checklist_template_id",
                table: "visit_schedules",
                column: "checklist_template_id");

            migrationBuilder.CreateIndex(
                name: "IX_visit_schedules_created_by",
                table: "visit_schedules",
                column: "created_by");

            migrationBuilder.CreateIndex(
                name: "IX_visit_schedules_status_id",
                table: "visit_schedules",
                column: "status_id");

            migrationBuilder.CreateIndex(
                name: "IX_visit_schedules_visit_type_id",
                table: "visit_schedules",
                column: "visit_type_id");

            migrationBuilder.CreateIndex(
                name: "IX_weather_observations_created_by",
                table: "weather_observations",
                column: "created_by");

            migrationBuilder.CreateIndex(
                name: "IX_weather_observations_plot_id",
                table: "weather_observations",
                column: "plot_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "app_settings");

            migrationBuilder.DropTable(
                name: "attachments");

            migrationBuilder.DropTable(
                name: "case_assignments");

            migrationBuilder.DropTable(
                name: "case_notes");

            migrationBuilder.DropTable(
                name: "case_recommendations");

            migrationBuilder.DropTable(
                name: "case_status_logs");

            migrationBuilder.DropTable(
                name: "case_status_transitions");

            migrationBuilder.DropTable(
                name: "contracts");

            migrationBuilder.DropTable(
                name: "coop_memberships");

            migrationBuilder.DropTable(
                name: "cost_entries");

            migrationBuilder.DropTable(
                name: "delivery_items");

            migrationBuilder.DropTable(
                name: "escrow_accounts");

            migrationBuilder.DropTable(
                name: "expert_regions");

            migrationBuilder.DropTable(
                name: "farmer_profiles");

            migrationBuilder.DropTable(
                name: "harvest_records");

            migrationBuilder.DropTable(
                name: "insurance_policies");

            migrationBuilder.DropTable(
                name: "notifications");

            migrationBuilder.DropTable(
                name: "plan_approvals");

            migrationBuilder.DropTable(
                name: "reminders");

            migrationBuilder.DropTable(
                name: "Roles");

            migrationBuilder.DropTable(
                name: "sale_allocations");

            migrationBuilder.DropTable(
                name: "settlements");

            migrationBuilder.DropTable(
                name: "soil_tests");

            migrationBuilder.DropTable(
                name: "tracking_sequences");

            migrationBuilder.DropTable(
                name: "visit_answers");

            migrationBuilder.DropTable(
                name: "weather_observations");

            migrationBuilder.DropTable(
                name: "cost_categories");

            migrationBuilder.DropTable(
                name: "batch_lines");

            migrationBuilder.DropTable(
                name: "deliveries");

            migrationBuilder.DropTable(
                name: "payments");

            migrationBuilder.DropTable(
                name: "expert_profiles");

            migrationBuilder.DropTable(
                name: "sales");

            migrationBuilder.DropTable(
                name: "checklist_template_items");

            migrationBuilder.DropTable(
                name: "field_visits");

            migrationBuilder.DropTable(
                name: "plan_lines");

            migrationBuilder.DropTable(
                name: "supplier_invoices");

            migrationBuilder.DropTable(
                name: "visit_schedules");

            migrationBuilder.DropTable(
                name: "catalog_items");

            migrationBuilder.DropTable(
                name: "plan_phases");

            migrationBuilder.DropTable(
                name: "procurement_batches");

            migrationBuilder.DropTable(
                name: "checklist_templates");

            migrationBuilder.DropTable(
                name: "units");

            migrationBuilder.DropTable(
                name: "plan_versions");

            migrationBuilder.DropTable(
                name: "suppliers");

            migrationBuilder.DropTable(
                name: "cases");

            migrationBuilder.DropTable(
                name: "case_statuses");

            migrationBuilder.DropTable(
                name: "plots");

            migrationBuilder.DropTable(
                name: "varieties");

            migrationBuilder.DropTable(
                name: "lookups");

            migrationBuilder.DropTable(
                name: "regions");

            migrationBuilder.DropTable(
                name: "users");

            migrationBuilder.DropTable(
                name: "crops");
        }
    }
}
