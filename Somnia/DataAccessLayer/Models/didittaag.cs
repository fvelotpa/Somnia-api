using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tabella Temporanea: ichiarazione IVA Annuale - Dati aggiuntivi ditta
/// </summary>
[PrimaryKey("codditt", "vdt_ianno", "vdt_isequ")]
[Table("didittaag")]
public partial class didittaag
{
    /// <summary>
    /// Codice ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Anno di competenza
    /// </summary>
    [Key]
    public short vdt_ianno { get; set; }

    /// <summary>
    /// Sequenza
    /// </summary>
    [Key]
    public short vdt_isequ { get; set; }

    /// <summary>
    /// [M1DT02 ]  Numero totale attività esercitate
    /// </summary>
    public short vdt_inumatt { get; set; }

    /// <summary>
    /// [M1DT21 ]  Tipo di liquidazione IVA : M_ensile/T_rimestrale/A_nnuale
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string vdt_itipoliq { get; set; } = null!;

    /// <summary>
    /// [M1DT22 ]  In caso di liquidaz.trimestrale : N_ormale/O_dontotecnico/S=art.73 c.1 e 74 c.4
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string vdt_itipotri { get; set; } = null!;

    /// <summary>
    /// [M1DT01 ]  Utilizzo crediti d&apos;imposta ? (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string vdt_icreimp { get; set; } = null!;

    /// <summary>
    /// [M1DT11 ]  In caso di attività cessata nell&apos;anno, indicare la data di cessazione dell&apos;attività
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? vdt_idatacatt { get; set; }

    /// <summary>
    /// [M1DT29 ]  Impresa artigiana ? (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string vdt_imprartig { get; set; } = null!;

    /// <summary>
    /// [M1DT30 ]  Modifica soggetto agricolo ? (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string vdt_imodsogag { get; set; } = null!;

    /// <summary>
    /// [M1DT43 ]  Cessione del credito da parte di società di gestione del risparmio ? (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string vdt_igestrisp { get; set; } = null!;

    /// <summary>
    /// [M1DT42 ]  Procedura concorsuale iniziata nel periodo ? (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string vdt_iprocconc { get; set; } = null!;

    /// <summary>
    /// [M1DT05 ]  Dichiarazione unica con compilazione del solo quadro VO ? (S/N) (S=non viene indicato il cod.attività su VA)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string vdt_isoloopz { get; set; } = null!;

    /// <summary>
    /// [M1DT26 ]  Dichiarazione correttiva nei termini ? (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string vdt_idichcor { get; set; } = null!;

    /// <summary>
    /// [M1DT33 ]  Dichiarazione integrativa ? (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string vdt_idichint { get; set; } = null!;

    /// <summary>
    /// [M1DT25 ]  Dichiarazione art.74 bis - Fallimento  ? (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string vdt_idichfal { get; set; } = null!;

    /// <summary>
    /// [M1DT24 ]  Dichiarazione predisposta da C_ontribuente/I_ntermediario/M_anuale  ? (C/I/M)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string vdt_idichpred { get; set; } = null!;

    /// <summary>
    /// [M1DT23 ]  Effettuare visto di conformità ? (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string vdt_ivistocon { get; set; } = null!;

    /// <summary>
    /// [M1DT34 ]  Effettuare visto di certificazione tributaria ? (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string vdt_ivistocer { get; set; } = null!;

    /// <summary>
    /// [M1DT28 ]  Amministrazione straordinaria o concordato preventivo ? (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string vdt_iammstra { get; set; } = null!;

    /// <summary>
    /// [M1DT41 ]  Dichiarazione emersione lavoro irregolare ? (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string vdt_idichemer { get; set; } = null!;

    /// <summary>
    /// [M1DT31 ]  Fusioni,scissioni o altre trasformazioni avvenute nell&apos;anno ? (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string vdt_itrasform { get; set; } = null!;

    /// <summary>
    /// [M1DT32 ]  Modalità di controllo : A=Soc.controllata / B=Soc.controllante / N=no ? (A/B/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string vdt_imodocont { get; set; } = null!;

    /// <summary>
    /// [M1DT12 ]  Se società controllante, indicare la data di cessazione del controllo
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? vdt_idatacont { get; set; }
}
