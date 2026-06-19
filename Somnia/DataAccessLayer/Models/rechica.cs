using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Chiusure cassa (RET)
/// </summary>
[PrimaryKey("cc_opnome", "cc_datchiu", "codditt")]
public partial class rechica
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// nome operatore (= id della cassa)
    /// </summary>
    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string cc_opnome { get; set; } = null!;

    /// <summary>
    /// data chiusura
    /// </summary>
    [Key]
    [Column(TypeName = "datetime")]
    public DateTime cc_datchiu { get; set; }

    /// <summary>
    /// saldo precedente contanti
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cc_salprecc { get; set; }

    /// <summary>
    /// saldo precedente assegni
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cc_salpreca { get; set; }

    /// <summary>
    /// totale incassi contanti
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cc_totincc { get; set; }

    /// <summary>
    /// totale incassi assegni
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cc_totinca { get; set; }

    /// <summary>
    /// totale vendite bancomat
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cc_totincb { get; set; }

    /// <summary>
    /// totale vendite carte di credito (visa)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cc_totincv { get; set; }

    /// <summary>
    /// totale vendite con finanziamento
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cc_totincf { get; set; }

    /// <summary>
    /// totale vendite con riba ed altro
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cc_totincr { get; set; }

    /// <summary>
    /// totale pagamenti  contanti
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cc_totpagc { get; set; }

    /// <summary>
    /// totale pagamenti  assegni (girati)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cc_totpaga { get; set; }

    /// <summary>
    /// totale versamenti  contanti
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cc_totversc { get; set; }

    /// <summary>
    /// totale versamenti  assegni
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cc_totversa { get; set; }

    /// <summary>
    /// totale prelev. contanti
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cc_totprelc { get; set; }

    /// <summary>
    /// totale prelev.  assegni
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cc_totprela { get; set; }

    /// <summary>
    /// saldo attuale  contanti
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cc_salattc { get; set; }

    /// <summary>
    /// saldo attuale  assegni
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cc_salatta { get; set; }

    /// <summary>
    /// totale corrispettivi del giorno
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cc_tcorr { get; set; }

    /// <summary>
    /// totale fatture emesse del giorno
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cc_tfatt { get; set; }

    /// <summary>
    /// totale note accredito emesse  del giorno
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cc_tnoteac { get; set; }

    /// <summary>
    /// totale incassi extra doc
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cc_tincext { get; set; }

    /// <summary>
    /// totale pagamenti extra doc
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cc_tpagext { get; set; }
}
