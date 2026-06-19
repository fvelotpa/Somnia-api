using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "ID", "utente")]
[Table("ZRT_CRM_Utenti_Gruppi")]
public partial class ZRT_CRM_Utenti_Gruppi
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int ID { get; set; }

    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string utente { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string? DescUte { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? UteGrup { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? utenteBUS { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? Interno { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? telefono { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? cellulare { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? email { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? uteemail { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? pwemail { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? SMTP { get; set; }

    public int? porta { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? SSL { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? tipinv { get; set; }

    public int? CRMGrup { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? VisEmail { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Datainizio { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DataFine { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? Note { get; set; }

    public int? Calendar { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? utegoogle { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? pwgoogle { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? uri { get; set; }
}
