using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Testata chiusura di cassa
/// </summary>
[PrimaryKey("codditt", "cc_progr")]
[Table("rechiusc")]
[Index("cc_progr", Name = "rechiusc_mc_progr")]
public partial class rechiusc
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// identificativo record
    /// </summary>
    [Key]
    public int cc_progr { get; set; }

    /// <summary>
    /// Data chiusura
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime cc_dachiu { get; set; }

    /// <summary>
    /// Ora chiusura
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cc_orachiu { get; set; }

    /// <summary>
    /// Nome operatore
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string cc_opnome { get; set; } = null!;

    /// <summary>
    /// Nome PC / Sessione terminal (per individuare l&apos;associazione fra PC e registratore di cassa da utilizzare)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string cc_codrepc { get; set; } = null!;

    /// <summary>
    /// totale fatture immediate emesse
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cc_totfattim { get; set; }

    /// <summary>
    /// totale fatture ricevute fiscali emesse
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cc_totfatricfi { get; set; }

    /// <summary>
    /// totale corrispettivi
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cc_totcorr { get; set; }

    /// <summary>
    /// totale ricevute fiscali emesse
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cc_totricfis { get; set; }

    /// <summary>
    /// totale note di accredito emesse
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cc_totnotaccr { get; set; }

    /// <summary>
    /// Codice Valuta 1
    /// </summary>
    public short cc_codvaluta1 { get; set; }

    /// <summary>
    /// Codice Valuta 2
    /// </summary>
    public short cc_codvaluta2 { get; set; }

    /// <summary>
    /// Codice Valuta 3
    /// </summary>
    public short cc_codvaluta3 { get; set; }

    /// <summary>
    /// Codice Valuta 4
    /// </summary>
    public short cc_codvaluta4 { get; set; }

    /// <summary>
    /// Codice Valuta 5
    /// </summary>
    public short cc_codvaluta5 { get; set; }

    /// <summary>
    /// totale corrispettivi
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cc_totddt { get; set; }

    /// <summary>
    /// Pezzi cent 1
    /// </summary>
    public short cc_cent01 { get; set; }

    /// <summary>
    /// Pezzi cent 2
    /// </summary>
    public short cc_cent02 { get; set; }

    /// <summary>
    /// Pezzi cent 5
    /// </summary>
    public short cc_cent05 { get; set; }

    /// <summary>
    /// Pezzi cent 10
    /// </summary>
    public short cc_cent10 { get; set; }

    /// <summary>
    /// Pezzi cent 20
    /// </summary>
    public short cc_cent20 { get; set; }

    /// <summary>
    /// Pezzi cent 50
    /// </summary>
    public short cc_cent50 { get; set; }

    /// <summary>
    /// Pezzi euro 1
    /// </summary>
    public short cc_euro01 { get; set; }

    /// <summary>
    /// Pezzi euro 2
    /// </summary>
    public short cc_euro02 { get; set; }

    /// <summary>
    /// Pezzi euro 5
    /// </summary>
    public short cc_euro05 { get; set; }

    /// <summary>
    /// Pezzi euro 10
    /// </summary>
    public short cc_euro10 { get; set; }

    /// <summary>
    /// Pezzi euro 20
    /// </summary>
    public short cc_euro20 { get; set; }

    /// <summary>
    /// Pezzi euro 50
    /// </summary>
    public short cc_euro50 { get; set; }

    /// <summary>
    /// Pezzi euro 100
    /// </summary>
    public short cc_euro100 { get; set; }

    /// <summary>
    /// Pezzi euro 200
    /// </summary>
    public short cc_euro200 { get; set; }

    /// <summary>
    /// Pezzi euro 500
    /// </summary>
    public short cc_euro500 { get; set; }
}
