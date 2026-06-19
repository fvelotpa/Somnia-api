using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tipi statistiche
/// </summary>
[PrimaryKey("tb_codtpst", "codditt")]
[Table("tabtpst")]
public partial class tabtpst
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice tipo statistica
    /// </summary>
    [Key]
    public short tb_codtpst { get; set; }

    /// <summary>
    /// Descrizione tipo statistica
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string tb_destpst { get; set; } = null!;

    /// <summary>
    /// Tipo statistica
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipostat { get; set; } = null!;

    /// <summary>
    /// Fatturato/consegnato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_fattcons { get; set; } = null!;

    /// <summary>
    /// Selezione livello 1
    /// </summary>
    [StringLength(25)]
    [Unicode(false)]
    public string tb_campo1 { get; set; } = null!;

    /// <summary>
    /// Selezione livello 2
    /// </summary>
    [StringLength(25)]
    [Unicode(false)]
    public string tb_campo2 { get; set; } = null!;

    /// <summary>
    /// Selezione livello 3
    /// </summary>
    [StringLength(25)]
    [Unicode(false)]
    public string tb_campo3 { get; set; } = null!;

    /// <summary>
    /// Ordinamento livello 1
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_ordinam1 { get; set; } = null!;

    /// <summary>
    /// Ordinamento livello 2
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_ordinam2 { get; set; } = null!;

    /// <summary>
    /// Ordinamento livello 3
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_ordinam3 { get; set; } = null!;

    /// <summary>
    /// Codice articolo iniziale
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_codarti { get; set; }

    /// <summary>
    /// Codice articolo finale
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_codartf { get; set; }

    /// <summary>
    /// Codice magazzino iniziale
    /// </summary>
    public short tb_codmagi { get; set; }

    /// <summary>
    /// Codice magazzino finale
    /// </summary>
    public short tb_codmagf { get; set; }

    /// <summary>
    /// Conto iniziale
    /// </summary>
    public int tb_contoi { get; set; }

    /// <summary>
    /// Conto finale
    /// </summary>
    public int tb_contof { get; set; }

    /// <summary>
    /// Codice zona iniziale
    /// </summary>
    public short tb_codzoni { get; set; }

    /// <summary>
    /// Codice zona finale
    /// </summary>
    public short tb_codzonf { get; set; }

    /// <summary>
    /// Codice categoria iniziale
    /// </summary>
    public short tb_codcati { get; set; }

    /// <summary>
    /// Codice categoria finale
    /// </summary>
    public short tb_codcatf { get; set; }

    /// <summary>
    /// Codice agente iniziale
    /// </summary>
    public short tb_codagei { get; set; }

    /// <summary>
    /// Codice agente finale
    /// </summary>
    public short tb_codagef { get; set; }

    /// <summary>
    /// Agente 1 cliente iniziale
    /// </summary>
    public short tb_agente1i { get; set; }

    /// <summary>
    /// Agente 1 cliente finale
    /// </summary>
    public short tb_agente1f { get; set; }

    /// <summary>
    /// Agente 2 cliente iniziale
    /// </summary>
    public short tb_agente2i { get; set; }

    /// <summary>
    /// Agente 2 cliente finale
    /// </summary>
    public short tb_agente2f { get; set; }

    /// <summary>
    /// Gruppo merciologico iniziale
    /// </summary>
    public short tb_codgrui { get; set; }

    /// <summary>
    /// Gruppo merciologico finale
    /// </summary>
    public short tb_codgruf { get; set; }

    /// <summary>
    /// Sottogruppo merc. iniziale
    /// </summary>
    public short tb_codsgri { get; set; }

    /// <summary>
    /// Sottogruppo merc. finale
    /// </summary>
    public short tb_codsgrf { get; set; }

    /// <summary>
    /// Da fatturato valore
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_fatturi { get; set; }

    /// <summary>
    /// A fatturato valore
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_fatturf { get; set; }

    /// <summary>
    /// Da quantità
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_quanti { get; set; }

    /// <summary>
    /// A quantità
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_quantf { get; set; }

    /// <summary>
    /// Causale magazzino iniziale
    /// </summary>
    public short tb_codcaui { get; set; }

    /// <summary>
    /// Causale magazzino finale
    /// </summary>
    public short tb_codcauf { get; set; }

    /// <summary>
    /// Linea iniziale (movmag)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string? tb_codfami { get; set; }

    /// <summary>
    /// Linea finale (movmag)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string? tb_codfamf { get; set; }

    /// <summary>
    /// Linea iniziale (articolo)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string? tb_famprodi { get; set; }

    /// <summary>
    /// Linea finale (articolo)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string? tb_famprodf { get; set; }

    /// <summary>
    /// Classe provvigione articolo iniziale
    /// </summary>
    public short tb_provvari { get; set; }

    /// <summary>
    /// Classe provvigione articolo finale
    /// </summary>
    public short tb_provvarf { get; set; }

    /// <summary>
    /// Classe sconto articolo iniziale
    /// </summary>
    public short tb_scontari { get; set; }

    /// <summary>
    /// Classe sconto articolo finale
    /// </summary>
    public short tb_scontarf { get; set; }

    /// <summary>
    /// Classe provvigione clienti iniziale
    /// </summary>
    public short tb_provvcli { get; set; }

    /// <summary>
    /// Classe provvigione clienti finale
    /// </summary>
    public short tb_provvclf { get; set; }

    /// <summary>
    /// Classe sconto clienti iniziale
    /// </summary>
    public short tb_scontcli { get; set; }

    /// <summary>
    /// Classe sconto clienti finale
    /// </summary>
    public short tb_scontclf { get; set; }

    /// <summary>
    /// Fornitore1 iniziale
    /// </summary>
    public int tb_forn1i { get; set; }

    /// <summary>
    /// Fornitore1 finale
    /// </summary>
    public int tb_forn1f { get; set; }

    /// <summary>
    /// Fornitore2 iniziale
    /// </summary>
    public int tb_forn2i { get; set; }

    /// <summary>
    /// Fornitore2 finale
    /// </summary>
    public int tb_forn2f { get; set; }

    /// <summary>
    /// Contropartita iiniziale
    /// </summary>
    public short tb_contropi { get; set; }

    /// <summary>
    /// Contropartita finale
    /// </summary>
    public short tb_contropf { get; set; }

    /// <summary>
    /// Cod. destin. inizile
    /// </summary>
    public int tb_coddesti { get; set; }

    /// <summary>
    /// Cod. destin. finale
    /// </summary>
    public int tb_coddestf { get; set; }

    /// <summary>
    /// fase iniziale
    /// </summary>
    public short tb_fasei { get; set; }

    /// <summary>
    /// fase finale
    /// </summary>
    public short tb_fasef { get; set; }

    /// <summary>
    /// agente destinazione  iiniziale
    /// </summary>
    public short tb_agedesti { get; set; }

    /// <summary>
    /// agente destinazione finale
    /// </summary>
    public short tb_agedestf { get; set; }

    /// <summary>
    /// zona destinazione  iiniziale
    /// </summary>
    public short tb_zondesti { get; set; }

    /// <summary>
    /// zona destinazione finale
    /// </summary>
    public short tb_zondestf { get; set; }

    /// <summary>
    /// Agente 3 cliente iniziale
    /// </summary>
    public short tb_agente3i { get; set; }

    /// <summary>
    /// Agente 3 cliente finale
    /// </summary>
    public short tb_agente3f { get; set; }

    /// <summary>
    /// Agente 4 cliente iniziale
    /// </summary>
    public short tb_agente4i { get; set; }

    /// <summary>
    /// Agente 4 cliente finale
    /// </summary>
    public short tb_agente4f { get; set; }

    /// <summary>
    /// Agente 5 cliente iniziale
    /// </summary>
    public short tb_agente5i { get; set; }

    /// <summary>
    /// Agente 5 cliente finale
    /// </summary>
    public short tb_agente5f { get; set; }
}
