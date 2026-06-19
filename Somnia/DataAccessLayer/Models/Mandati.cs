using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "ma_progr")]
[Table("Mandati")]
public partial class Mandati
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// identificativo record
    /// </summary>
    [Key]
    public int ma_progr { get; set; }

    /// <summary>
    /// Cod.  Agente (TABCAGE)
    /// </summary>
    public short ma_codagen { get; set; }

    /// <summary>
    /// Codice conto (ANAGRA)
    /// </summary>
    public int ma_conto { get; set; }

    /// <summary>
    /// Codice Destinazione (DESTDIV)
    /// </summary>
    public int ma_coddest { get; set; }

    /// <summary>
    /// Cod. zona (TABZONE)
    /// </summary>
    public short ma_codzone { get; set; }

    /// <summary>
    /// Cod. categoria (TABCATE)
    /// </summary>
    public short ma_codcate { get; set; }

    /// <summary>
    /// Tipo Classificazione Anagrafica (&apos;C&apos;, &apos;F&apos;, &apos;S&apos;)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ma_anaclatipo { get; set; } = null!;

    /// <summary>
    /// Codice Classificazione Anagrafica 1 (ANACLAS1)
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string ma_anacla1 { get; set; } = null!;

    /// <summary>
    /// Codice Classificazione Anagrafica 2 (ANACLAS2)
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string ma_anacla2 { get; set; } = null!;

    /// <summary>
    /// Codice Classificazione Anagrafica 3 (ANACLAS3)
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string ma_anacla3 { get; set; } = null!;

    /// <summary>
    /// Codice Classificazione Anagrafica 4 (ANACLAS4)
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string ma_anacla4 { get; set; } = null!;

    /// <summary>
    /// Codice Classificazione Anagrafica 5 (ANACLAS5)
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string ma_anacla5 { get; set; } = null!;

    /// <summary>
    /// Classe Provv. cliente
    /// </summary>
    public short ma_codcpcl { get; set; }

    /// <summary>
    /// Codice Articolo (ARTICO)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string ma_codart { get; set; } = null!;

    /// <summary>
    /// Codice Gruppo Merceologico (TABGMER)
    /// </summary>
    public short ma_codgmer { get; set; }

    /// <summary>
    /// Codice Sottogruppo Merceologico (TABSGME)
    /// </summary>
    public short ma_codsgme { get; set; }

    /// <summary>
    /// Codice Famiglia/linea (TABCFAM)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string ma_codcfam { get; set; } = null!;

    /// <summary>
    /// Codice Classificazione Articolo 1 (ARTCLAS1)
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string ma_artcla1 { get; set; } = null!;

    /// <summary>
    /// Codice Classificazione Articolo 2 (ARTCLAS2)
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string ma_artcla2 { get; set; } = null!;

    /// <summary>
    /// Codice Classificazione Articolo 3 (ARTCLAS3)
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string ma_artcla3 { get; set; } = null!;

    /// <summary>
    /// Codice Classificazione Articolo 4 (ARTCLAS4)
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string ma_artcla4 { get; set; } = null!;

    /// <summary>
    /// Codice Classificazione Articolo 5 (ARTCLAS5)
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string ma_artcla5 { get; set; } = null!;

    /// <summary>
    /// Classe Provv. Articolo
    /// </summary>
    public short ma_codcpar { get; set; }

    /// <summary>
    /// Data inizio validità provv
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ma_datainizio { get; set; }

    /// <summary>
    /// Data fine validità provv
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ma_datafine { get; set; }

    /// <summary>
    /// Escludi S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ma_includi { get; set; } = null!;

    /// <summary>
    /// Priorità Mandato
    /// </summary>
    public short ma_priorita { get; set; }
}
