using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "codditt")]
[Table("TTANADITAU")]
public partial class TTANADITAU
{
    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Codice ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Ufficio Unico Agenzia delle Entrate           [tabunic]
    /// </summary>
    public short au_coduffun { get; set; }

    /// <summary>
    /// Codice Concessione                                          [tabconc]
    /// </summary>
    public short au_codconce { get; set; }

    /// <summary>
    /// Ufficio fiscale competente dello Stato Estero
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string au_ufffisest { get; set; } = null!;

    /// <summary>
    /// Albo artigiani  :        ditta iscritta all&apos;albo ? (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string au_artfliscr { get; set; } = null!;

    /// <summary>
    ///                               descrizione ufficio
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string au_artdesc { get; set; } = null!;

    /// <summary>
    ///                               codice provincia                 [tabprov]
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string au_artprov { get; set; } = null!;

    /// <summary>
    ///                               numero iscrizione
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string au_artnum { get; set; } = null!;

    /// <summary>
    ///                               data      iscrizione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? au_artdata { get; set; }

    /// <summary>
    /// Registro Imprese :   descrizione ufficio
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string au_reidesc { get; set; } = null!;

    /// <summary>
    ///                               codice   provincia               [tabprov]
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string au_reiprov { get; set; } = null!;

    /// <summary>
    ///                               numero iscrizione (vecchio codice)
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string au_reinum { get; set; } = null!;

    /// <summary>
    ///                               data      iscrizione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? au_reidata { get; set; }

    /// <summary>
    /// Camera Commercio:descrizione CCIAA  (riferita alla sede attività indicata in tabanaz)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string au_cciaades { get; set; } = null!;

    /// <summary>
    ///                               codice   provincia               [tabprov]
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string au_cciaaprov { get; set; } = null!;

    /// <summary>
    ///                               numero REA
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string au_cciaanum { get; set; } = null!;

    /// <summary>
    ///                               data      iscrizione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? au_cciaadata { get; set; }

    /// <summary>
    ///                               assoggettamento diritto annuale ? (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string au_cciaaflas { get; set; } = null!;

    /// <summary>
    ///                               importo versato Anno Precedente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal au_cciaaverp { get; set; }

    /// <summary>
    ///                               importo versato Anno Corrente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal au_cciaaverc { get; set; }

    /// <summary>
    ///                               codice tipo unità locale (TUL)    [tabctul]
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string? au_cciaattul { get; set; }

    /// <summary>
    /// INPS titolare  :         codice identificativo
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string au_inpstcod { get; set; } = null!;

    /// <summary>
    ///                               controcodice CIN
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string au_inpstccod { get; set; } = null!;

    /// <summary>
    ///                               codice sede INPS               [tabinps]
    /// </summary>
    public short au_inpstsede { get; set; }

    /// <summary>
    ///                               data iscrizione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? au_inpstdata { get; set; }

    /// <summary>
    /// INPS azienda :         numero di matricola
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string au_inpsacod { get; set; } = null!;

    /// <summary>
    ///                               codice sede INPS               [tabinps]
    /// </summary>
    public short au_inpsasede { get; set; }

    /// <summary>
    ///                               data iscrizione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? au_inpsadata { get; set; }

    /// <summary>
    /// INAIL azienda :        numero posizione assicurativa
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string au_inailacod { get; set; } = null!;

    /// <summary>
    ///                               controcodice ditta
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string au_inailaccod { get; set; } = null!;

    /// <summary>
    ///                               codice sede INAIL              [tabinail]
    /// </summary>
    public short au_inailasede { get; set; }

    /// <summary>
    ///                               data iscrizione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? au_inailadata { get; set; }

    /// <summary>
    /// Agricoltore montano ? (S/N)   (per compilazione mod.AA7/AA9)                                                                                                        #
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string au_flagrmo { get; set; } = null!;
}
