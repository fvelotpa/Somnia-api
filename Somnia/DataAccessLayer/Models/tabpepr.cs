using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Personalizzazione Produzione
/// </summary>
[PrimaryKey("codditt", "tb_codpepr")]
[Table("tabpepr")]
public partial class tabpepr
{
    /// <summary>
    /// Codice ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice personalizzazione produzione
    /// </summary>
    [Key]
    public short tb_codpepr { get; set; }

    /// <summary>
    /// Gestione dei Cicli Esterni
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_cicliesterni { get; set; } = null!;

    /// <summary>
    /// Gestione della versione della Distinta Base
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_dbvers { get; set; } = null!;

    /// <summary>
    /// Codice Magazzino Interno Transito
    /// </summary>
    public short tb_maginttrans { get; set; }

    /// <summary>
    /// Usa magazzino interno transito anche su magazzini interni
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_magtransmagint { get; set; } = null!;

    /// <summary>
    /// Usa magazzino interno transito stock
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_maginttransstock { get; set; } = null!;

    /// <summary>
    /// Mrp: nuova gestione della determinazione dei magazzini, presa da artico e artmagcar invece che da diba (S= abilitata, N= disabilitata)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mrpmagaz { get; set; } = null!;

    /// <summary>
    /// Mrp: considera anche la disponibilità della commessa predefinita (solo LLC)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_conscommpredef { get; set; } = null!;

    /// <summary>
    /// Cod. Commessa predefinita
    /// </summary>
    public int tb_commpredef { get; set; }

    /// <summary>
    /// Tipo codifica campo versione: 0 = Alfanumerico, 1 = Numerico, 2 = 2 numeri + 1 lettera
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_codificavers { get; set; } = null!;

    /// <summary>
    /// Applica il magazzino di prov. cliente, nelle proposte di impegni di produzione
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_appmagcli { get; set; } = null!;

    /// <summary>
    /// Conto lavoro attivo manuale
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_clavman { get; set; } = null!;

    /// <summary>
    /// Mrp: applica commessa predefinita per articoli a gestione Ordini/Impegni
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_applcommpredefordimp { get; set; } = null!;

    /// <summary>
    /// Gestione conto lavoro passivo da impegni di produzione
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_gestipcl { get; set; } = null!;

    /// <summary>
    /// Mrp: gestione a stabilimenti separati
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_gestab { get; set; } = null!;

    /// <summary>
    /// RDA/RDO solo per gli acquisti (ordini fornitori)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_rdardosoloacq { get; set; } = null!;
}
