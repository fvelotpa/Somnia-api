using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Anagrafica ditta : dati aggiuntivi contab.analitica dc
/// </summary>
[PrimaryKey("tb_codpecx", "codditt")]
[Table("tabpecx")]
[Index("codditt", Name = "tabpecx_codditt1")]
[Index("tb_codpecx", Name = "tabpecx_tb_codpecg")]
public partial class tabpecx
{
    /// <summary>
    /// Cod. (1 sempre)
    /// </summary>
    [Key]
    public short tb_codpecx { get; set; }

    /// <summary>
    /// cod ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Conto collegamento DARE no gestione date
    /// </summary>
    public int tb_dcontocoll { get; set; }

    /// <summary>
    /// Conto collegamento DARE gestione periodo comp. economica
    /// </summary>
    public int tb_dcontocolls { get; set; }

    /// <summary>
    /// Conto collegamento DARE gestione data comp. economica
    /// </summary>
    public int tb_dcontocolld { get; set; }

    /// <summary>
    /// Conto collegamento AVERE no gestione date
    /// </summary>
    public int tb_acontocoll { get; set; }

    /// <summary>
    /// Conto collegamento AVERE gestione periodo comp. economica
    /// </summary>
    public int tb_acontocolls { get; set; }

    /// <summary>
    /// Conto collegamento AVERE gestione data comp. economica
    /// </summary>
    public int tb_acontocolld { get; set; }

    /// <summary>
    /// Causale ratei/risconti/costi ricavi posticipati/anticipati per movimenti di pura CA
    /// </summary>
    public short tb_caurateica { get; set; }

    /// <summary>
    /// Causale storno ratei/risconti/costi ricavi posticipati/anticipat per movimenti di pura CA
    /// </summary>
    public short tb_caustrateica { get; set; }

    /// <summary>
    /// Causale chiusura conti economici
    /// </summary>
    public short tb_cauchiuec { get; set; }

    /// <summary>
    /// Causale chiusura conti patrimoniale
    /// </summary>
    public short tb_cauchiupa { get; set; }

    /// <summary>
    /// Causale riapertura  conti patrimoniale
    /// </summary>
    public short tb_cauriap { get; set; }

    /// <summary>
    /// Causale qta prodotta nei carichi da produzione
    /// </summary>
    public short tb_cauqtapro { get; set; }

    /// <summary>
    /// controp. Sottoconto cliente generico per rilevare i clienti in ca (se = 0, i clienti non sono gestiti in ca)
    /// </summary>
    public short tb_contrclistd { get; set; }

    /// <summary>
    /// controp. Sottocontofornitore generico per rilevare i fornit in ca (se = 0, i forniti non sono gestiti in ca)
    /// </summary>
    public short tb_contrfornstd { get; set; }

    /// <summary>
    /// Causale per registrazione ritenute (bspepnrt)
    /// </summary>
    public short tb_caurit { get; set; }

    /// <summary>
    /// Causale per registrazione ammortamenti
    /// </summary>
    public short tb_cauamm { get; set; }

    /// <summary>
    /// Conto per chiusure annuali no gestione date
    /// </summary>
    public int tb_conchiu { get; set; }

    /// <summary>
    /// Conto per chiusure annuali gestione periodo comp. economica
    /// </summary>
    public int tb_conchius { get; set; }

    /// <summary>
    /// Conto per chiusure annuali gestione data comp. economica
    /// </summary>
    public int tb_conchiud { get; set; }

    /// <summary>
    /// Causale ribaltamenti
    /// </summary>
    public short tb_cauriba { get; set; }

    /// <summary>
    /// Conto ribaltamenti generico no gestione date
    /// </summary>
    public int tb_contoriba { get; set; }

    /// <summary>
    /// Conto ribaltamenti generico gestione periodo comp. economica
    /// </summary>
    public int tb_contoribas { get; set; }

    /// <summary>
    /// Conto ribaltamenti generico gestione data comp. economica
    /// </summary>
    public int tb_contoribad { get; set; }
}
