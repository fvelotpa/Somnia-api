using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "codditt", "tb_datfin", "tb_tipovar")]
[Table("TTANADITVA")]
public partial class TTANADITVA
{
    [Key]
    public int instid { get; set; }

    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// data inizio validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_datini { get; set; }

    /// <summary>
    /// data fine validità
    /// </summary>
    [Key]
    [Column(TypeName = "datetime")]
    public DateTime tb_datfin { get; set; }

    /// <summary>
    /// tipo variaz. : C=capitale A=attività N=natura giuridica
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipovar { get; set; } = null!;

    /// <summary>
    /// Se PG-Capitale sociale:valore deliberato   complessivo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_vcapdelco { get; set; }

    /// <summary>
    ///                                  valore sottoscritto complessivo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_vcapsotco { get; set; }

    /// <summary>
    ///                                  valore versato      complessivo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_vcapverco { get; set; }

    /// <summary>
    ///                                  valore unitario      quota/azione
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_vcapvalaz { get; set; }

    /// <summary>
    ///                                  numero                quote/azioni
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_vcapnumaz { get; set; }

    /// <summary>
    /// Attività prevalente ai fini contabili : codice            [tabista]  (Se diverso da quello std ai fini IVA con anno fine es.cont)
    /// </summary>
    [StringLength(6)]
    [Unicode(false)]
    public string tb_vcodattx { get; set; } = null!;

    /// <summary>
    /// Descrizione attivita&apos;
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_vdescatt { get; set; }

    /// <summary>
    /// Cod. Natura giuridica [tabngiu]
    /// </summary>
    public short tb_vnatura { get; set; }
}
