using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "cp_codcamp", "cp_progr")]
[Table("campatt")]
public partial class campatt
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Campagna
    /// </summary>
    [Key]
    public short cp_codcamp { get; set; }

    /// <summary>
    /// Progressivo
    /// </summary>
    [Key]
    public int cp_progr { get; set; }

    /// <summary>
    /// Cod. id. lista selezionata
    /// </summary>
    public short cp_codlsel { get; set; }

    /// <summary>
    /// Status (A:attivo, N=annullato)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cp_status { get; set; } = null!;

    /// <summary>
    /// Motivazione di stato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cp_codmsta { get; set; } = null!;

    /// <summary>
    /// Oggetto
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string cp_oggetto { get; set; } = null!;

    /// <summary>
    /// cod. tipo att. /contatto (da qui poi si deduce se e-mail, appuntam., telef. ecc. con specifica tipologia) (tabtaco)
    /// </summary>
    public short cp_codtaco { get; set; }

    /// <summary>
    /// Nome operatore proprietario &apos; new crm : rel 15
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string cp_opnomeinc { get; set; } = null!;

    /// <summary>
    /// data prev esecuzione (per appunt.)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? cp_dataprev { get; set; }

    /// <summary>
    /// ora prev. esecuzione (per app.)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cp_oraprev { get; set; }

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? cp_note { get; set; }

    /// <summary>
    /// Data ultimo aggiorn.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? cp_ultagg { get; set; }

    /// <summary>
    /// Nome op. ultima modifica
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? cp_opnome { get; set; }
}
