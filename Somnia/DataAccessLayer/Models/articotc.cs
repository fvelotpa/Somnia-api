using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Anagrafica Articoli - aggiunte (TCO)
/// </summary>
[PrimaryKey("art_codart", "codditt")]
[Table("articotc")]
public partial class articotc
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Articolo
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string art_codart { get; set; } = null!;

    /// <summary>
    /// cod. forma
    /// </summary>
    public short art_codform { get; set; }

    /// <summary>
    /// cod. direttiva
    /// </summary>
    public short art_coddire { get; set; }

    /// <summary>
    /// Oggetto OLE (immagine prodotto, jpg)
    /// </summary>
    public byte[]? art_ole { get; set; }

    /// <summary>
    /// Nome file immagine jpg, percorso completo (di rete)
    /// </summary>
    [StringLength(255)]
    public string? art_nomefile { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_sm01 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_sm02 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_sm03 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_sm04 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_sm05 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_sm06 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_sm07 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_sm08 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_sm09 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_sm10 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_sm11 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_sm12 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_sm13 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_sm14 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_sm15 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_sm16 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_sm17 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_sm18 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_sm19 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_sm20 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_sm21 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_sm22 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_sm23 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_sm24 { get; set; }

    /// <summary>
    /// Scota Massima (quantita&apos;) 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_sx01 { get; set; }

    /// <summary>
    /// Scota Massima (quantita&apos;) 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_sx02 { get; set; }

    /// <summary>
    /// Scota Massima (quantita&apos;) 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_sx03 { get; set; }

    /// <summary>
    /// Scota Massima (quantita&apos;) 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_sx04 { get; set; }

    /// <summary>
    /// Scota Massima (quantita&apos;) 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_sx05 { get; set; }

    /// <summary>
    /// Scota Massima (quantita&apos;) 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_sx06 { get; set; }

    /// <summary>
    /// Scota Massima (quantita&apos;) 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_sx07 { get; set; }

    /// <summary>
    /// Scota Massima (quantita&apos;) 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_sx08 { get; set; }

    /// <summary>
    /// Scota Massima (quantita&apos;) 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_sx09 { get; set; }

    /// <summary>
    /// Scota Massima (quantita&apos;) 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_sx10 { get; set; }

    /// <summary>
    /// Scota Massima (quantita&apos;) 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_sx11 { get; set; }

    /// <summary>
    /// Scota Massima (quantita&apos;) 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_sx12 { get; set; }

    /// <summary>
    /// Scota Massima (quantita&apos;) 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_sx13 { get; set; }

    /// <summary>
    /// Scota Massima (quantita&apos;) 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_sx14 { get; set; }

    /// <summary>
    /// Scota Massima (quantita&apos;) 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_sx15 { get; set; }

    /// <summary>
    /// Scota Massima (quantita&apos;) 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_sx16 { get; set; }

    /// <summary>
    /// Scota Massima (quantita&apos;) 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_sx17 { get; set; }

    /// <summary>
    /// Scota Massima (quantita&apos;) 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_sx18 { get; set; }

    /// <summary>
    /// Scota Massima (quantita&apos;) 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_sx19 { get; set; }

    /// <summary>
    /// Scota Massima (quantita&apos;) 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_sx20 { get; set; }

    /// <summary>
    /// Scota Massima (quantita&apos;) 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_sx21 { get; set; }

    /// <summary>
    /// Scota Massima (quantita&apos;) 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_sx22 { get; set; }

    /// <summary>
    /// Scota Massima (quantita&apos;) 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_sx23 { get; set; }

    /// <summary>
    /// Scota Massima (quantita&apos;) 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_sx24 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_mo01 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_mo02 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_mo03 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_mo04 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_mo05 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_mo06 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_mo07 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_mo08 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_mo09 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_mo10 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_mo11 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_mo12 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_mo13 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_mo14 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_mo15 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_mo16 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_mo17 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_mo18 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_mo19 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_mo20 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_mo21 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_mo22 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_mo23 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_mo24 { get; set; }

    /// <summary>
    /// Scorta sicurezza  (quantita&apos;) 01 taglia (non usao per ora)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_ss01 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_ss02 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_ss03 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_ss04 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_ss05 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_ss06 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_ss07 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_ss08 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_ss09 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_ss10 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_ss11 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_ss12 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_ss13 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_ss14 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_ss15 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_ss16 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_ss17 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_ss18 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_ss19 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_ss20 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_ss21 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_ss22 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_ss23 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal art_ss24 { get; set; }

    /// <summary>
    /// Art. bloccato (in fase di revis.) (S = Sempre, N = Mai, D = Solo Doumenti, O = Solo Ordini\Proposte\Offerte)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string art_bl01 { get; set; } = null!;

    /// <summary>
    /// Art. bloccato (in fase di revis.) (S = Sempre, N = Mai, D = Solo Doumenti, O = Solo Ordini\Proposte\Offerte)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string art_bl02 { get; set; } = null!;

    /// <summary>
    /// Art. bloccato (in fase di revis.) (S = Sempre, N = Mai, D = Solo Doumenti, O = Solo Ordini\Proposte\Offerte)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string art_bl03 { get; set; } = null!;

    /// <summary>
    /// Art. bloccato (in fase di revis.) (S = Sempre, N = Mai, D = Solo Doumenti, O = Solo Ordini\Proposte\Offerte)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string art_bl04 { get; set; } = null!;

    /// <summary>
    /// Art. bloccato (in fase di revis.) (S = Sempre, N = Mai, D = Solo Doumenti, O = Solo Ordini\Proposte\Offerte)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string art_bl05 { get; set; } = null!;

    /// <summary>
    /// Art. bloccato (in fase di revis.) (S = Sempre, N = Mai, D = Solo Doumenti, O = Solo Ordini\Proposte\Offerte)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string art_bl06 { get; set; } = null!;

    /// <summary>
    /// Art. bloccato (in fase di revis.) (S = Sempre, N = Mai, D = Solo Doumenti, O = Solo Ordini\Proposte\Offerte)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string art_bl07 { get; set; } = null!;

    /// <summary>
    /// Art. bloccato (in fase di revis.) (S = Sempre, N = Mai, D = Solo Doumenti, O = Solo Ordini\Proposte\Offerte)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string art_bl08 { get; set; } = null!;

    /// <summary>
    /// Art. bloccato (in fase di revis.) (S = Sempre, N = Mai, D = Solo Doumenti, O = Solo Ordini\Proposte\Offerte)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string art_bl09 { get; set; } = null!;

    /// <summary>
    /// Art. bloccato (in fase di revis.) (S = Sempre, N = Mai, D = Solo Doumenti, O = Solo Ordini\Proposte\Offerte)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string art_bl10 { get; set; } = null!;

    /// <summary>
    /// Art. bloccato (in fase di revis.) (S = Sempre, N = Mai, D = Solo Doumenti, O = Solo Ordini\Proposte\Offerte)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string art_bl11 { get; set; } = null!;

    /// <summary>
    /// Art. bloccato (in fase di revis.) (S = Sempre, N = Mai, D = Solo Doumenti, O = Solo Ordini\Proposte\Offerte)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string art_bl12 { get; set; } = null!;

    /// <summary>
    /// Art. bloccato (in fase di revis.) (S = Sempre, N = Mai, D = Solo Doumenti, O = Solo Ordini\Proposte\Offerte)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string art_bl13 { get; set; } = null!;

    /// <summary>
    /// Art. bloccato (in fase di revis.) (S = Sempre, N = Mai, D = Solo Doumenti, O = Solo Ordini\Proposte\Offerte)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string art_bl14 { get; set; } = null!;

    /// <summary>
    /// Art. bloccato (in fase di revis.) (S = Sempre, N = Mai, D = Solo Doumenti, O = Solo Ordini\Proposte\Offerte)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string art_bl15 { get; set; } = null!;

    /// <summary>
    /// Art. bloccato (in fase di revis.) (S = Sempre, N = Mai, D = Solo Doumenti, O = Solo Ordini\Proposte\Offerte)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string art_bl16 { get; set; } = null!;

    /// <summary>
    /// Art. bloccato (in fase di revis.) (S = Sempre, N = Mai, D = Solo Doumenti, O = Solo Ordini\Proposte\Offerte)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string art_bl17 { get; set; } = null!;

    /// <summary>
    /// Art. bloccato (in fase di revis.) (S = Sempre, N = Mai, D = Solo Doumenti, O = Solo Ordini\Proposte\Offerte)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string art_bl18 { get; set; } = null!;

    /// <summary>
    /// Art. bloccato (in fase di revis.) (S = Sempre, N = Mai, D = Solo Doumenti, O = Solo Ordini\Proposte\Offerte)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string art_bl19 { get; set; } = null!;

    /// <summary>
    /// Art. bloccato (in fase di revis.) (S = Sempre, N = Mai, D = Solo Doumenti, O = Solo Ordini\Proposte\Offerte)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string art_bl20 { get; set; } = null!;

    /// <summary>
    /// Art. bloccato (in fase di revis.) (S = Sempre, N = Mai, D = Solo Doumenti, O = Solo Ordini\Proposte\Offerte)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string art_bl21 { get; set; } = null!;

    /// <summary>
    /// Art. bloccato (in fase di revis.) (S = Sempre, N = Mai, D = Solo Doumenti, O = Solo Ordini\Proposte\Offerte)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string art_bl22 { get; set; } = null!;

    /// <summary>
    /// Art. bloccato (in fase di revis.) (S = Sempre, N = Mai, D = Solo Doumenti, O = Solo Ordini\Proposte\Offerte)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string art_bl23 { get; set; } = null!;

    /// <summary>
    /// Art. bloccato (in fase di revis.) (S = Sempre, N = Mai, D = Solo Doumenti, O = Solo Ordini\Proposte\Offerte)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string art_bl24 { get; set; } = null!;
}
